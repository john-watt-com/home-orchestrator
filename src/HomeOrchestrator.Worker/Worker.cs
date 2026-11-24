using HomeOrchestrator.Core;
using Microsoft.Extensions.Options;

namespace HomeOrchestrator.Worker;

public sealed class Worker : BackgroundService
{
    private readonly ISqlHealthCheck _sqlHealthCheck;
    private readonly OrchestratorOptions _options;
    private readonly ILogger<Worker> _logger;

    public Worker(
        ISqlHealthCheck sqlHealthCheck,
        IOptions<OrchestratorOptions> options,
        ILogger<Worker> logger)
    {
        _sqlHealthCheck = sqlHealthCheck;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromSeconds(Math.Max(5, _options.HeartbeatIntervalSeconds));
        _logger.LogInformation(
            "Home orchestrator Worker started. Heartbeat every {IntervalSeconds}s. Host={Host}",
            interval.TotalSeconds,
            Environment.MachineName);

        while (!stoppingToken.IsCancellationRequested)
        {
            var result = await _sqlHealthCheck.CheckAsync(stoppingToken);

            if (result.Ok)
            {
                _logger.LogInformation(
                    "SQL health OK at {CheckedAt:o}. HeartbeatRow={HeartbeatRow}. {Detail}",
                    result.CheckedAt,
                    result.HeartbeatRowWritten,
                    result.Detail);
            }
            else
            {
                _logger.LogWarning(
                    "SQL health FAILED at {CheckedAt:o}. {Detail}",
                    result.CheckedAt,
                    result.Detail);
            }

            try
            {
                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("Home orchestrator Worker stopping.");
    }
}
