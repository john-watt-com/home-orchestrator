namespace HomeOrchestrator.Core;

public sealed class OrchestratorOptions
{
    public const string SectionName = "Orchestrator";

    /// <summary>Seconds between SQL health checks. Default 60.</summary>
    public int HeartbeatIntervalSeconds { get; set; } = 60;
}
