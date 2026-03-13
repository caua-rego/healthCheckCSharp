namespace healthCheckC_.NETMaui.Diagnostics.Contracts;

public sealed record HealthReportResponse(
    string Status,
    TimeSpan TotalDuration,
    DateTimeOffset TimestampUtc,
    IReadOnlyList<DependencyCheckResponse> Checks);
