using System.Net;
using HomeOrchestrator.Core;
using Microsoft.Data.SqlClient;

namespace HomeOrchestrator.Worker;

public sealed class SqlHealthCheck : ISqlHealthCheck
{
    private readonly string _connectionString;
    private readonly ILogger<SqlHealthCheck> _logger;

    public SqlHealthCheck(IConfiguration configuration, ILogger<SqlHealthCheck> logger)
    {
        _logger = logger;
        _connectionString =
            configuration["SQL_CONNECTION_STRING"]
            ?? configuration.GetConnectionString("HomeDashboard")
            ?? throw new InvalidOperationException(
                "SQL connection string is not set. Set SQL_CONNECTION_STRING (env) or ConnectionStrings:HomeDashboard. See .env.example.");

        if (_connectionString.Contains("{your_password}", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Replace {your_password} in the SQL connection string with the real password.");
        }
    }

    public async Task<SqlHealthResult> CheckAsync(CancellationToken cancellationToken)
    {
        var checkedAt = DateTimeOffset.UtcNow;
        var hostName = Dns.GetHostName();

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using (var ping = new SqlCommand("SELECT 1", connection))
            {
                _ = await ping.ExecuteScalarAsync(cancellationToken);
            }

            var heartbeatWritten = await TryWriteHeartbeatAsync(
                connection,
                hostName,
                checkedAt,
                ok: true,
                detail: "SELECT 1 ok",
                cancellationToken);

            return new SqlHealthResult(true, "SELECT 1 ok", heartbeatWritten, checkedAt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SQL health check failed");
            return new SqlHealthResult(false, ex.Message, HeartbeatRowWritten: false, checkedAt);
        }
    }

    private static async Task<bool> TryWriteHeartbeatAsync(
        SqlConnection connection,
        string hostName,
        DateTimeOffset checkedAt,
        bool ok,
        string detail,
        CancellationToken cancellationToken)
    {
        // Table is optional until db/schema.sql is applied.
        const string sql = """
            IF OBJECT_ID(N'dbo.OrchestratorHeartbeat', N'U') IS NOT NULL
            BEGIN
                INSERT INTO dbo.OrchestratorHeartbeat (HostName, CheckedAt, Ok, Detail)
                VALUES (@HostName, @CheckedAt, @Ok, @Detail);
            END
            """;

        await using var cmd = new SqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@HostName", hostName);
        cmd.Parameters.AddWithValue("@CheckedAt", checkedAt.UtcDateTime);
        cmd.Parameters.AddWithValue("@Ok", ok);
        cmd.Parameters.AddWithValue("@Detail", detail.Length > 500 ? detail[..500] : detail);
        await cmd.ExecuteNonQueryAsync(cancellationToken);

        await using var exists = new SqlCommand(
            "SELECT CASE WHEN OBJECT_ID(N'dbo.OrchestratorHeartbeat', N'U') IS NULL THEN 0 ELSE 1 END",
            connection);
        var flag = (int)(await exists.ExecuteScalarAsync(cancellationToken) ?? 0);
        return flag == 1;
    }
}
