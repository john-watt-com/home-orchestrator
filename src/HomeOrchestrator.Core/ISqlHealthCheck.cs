namespace HomeOrchestrator.Core;

public interface ISqlHealthCheck
{
    Task<SqlHealthResult> CheckAsync(CancellationToken cancellationToken);
}
