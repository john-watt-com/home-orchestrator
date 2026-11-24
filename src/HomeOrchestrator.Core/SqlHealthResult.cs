namespace HomeOrchestrator.Core;

public sealed record SqlHealthResult(
    bool Ok,
    string Detail,
    bool HeartbeatRowWritten,
    DateTimeOffset CheckedAt);
