namespace healthCheckC_.NETMaui.Diagnostics.Contracts;

public sealed record ResourceUsageResponse(
    double WorkingSetMb,
    double ManagedHeapMb,
    int ThreadCount,
    long HandleCount);
