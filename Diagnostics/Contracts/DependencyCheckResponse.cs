namespace healthCheckC_.NETMaui.Diagnostics.Contracts;

public sealed record DependencyCheckResponse(
    string Name,
    string Status,
    string? Description,
    TimeSpan Duration,
    IReadOnlyDictionary<string, object?> Data);
