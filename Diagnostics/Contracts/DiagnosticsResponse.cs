namespace healthCheckC_.NETMaui.Diagnostics.Contracts;

public sealed record DiagnosticsResponse(
    string Service,
    string Version,
    string Environment,
    string MachineName,
    int ProcessId,
    string Framework,
    DateTimeOffset StartedAtUtc,
    TimeSpan Uptime,
    DateTimeOffset TimestampUtc,
    string OverallStatus,
    ResourceUsageResponse ResourceUsage,
    IReadOnlyList<DependencyCheckResponse> Checks);
