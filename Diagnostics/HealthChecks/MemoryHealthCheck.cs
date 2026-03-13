using healthCheckC_.NETMaui.Diagnostics.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace healthCheckC_.NETMaui.Diagnostics.HealthChecks;

public sealed class MemoryHealthCheck(IOptions<DiagnosticsOptions> options) : IHealthCheck
{
    private readonly DiagnosticsOptions _options = options.Value;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var managedHeapBytes = GC.GetTotalMemory(forceFullCollection: false);
        var managedHeapMb = BytesToMegabytes(managedHeapBytes);

        var data = new Dictionary<string, object?>
        {
            ["managedHeapMb"] = Math.Round(managedHeapMb, 2),
            ["degradedThresholdMb"] = _options.DegradedMemoryThresholdMb,
            ["unhealthyThresholdMb"] = _options.MemoryThresholdMb
        };

        if (managedHeapMb >= _options.MemoryThresholdMb)
        {
            return Task.FromResult(new HealthCheckResult(
                status: HealthStatus.Unhealthy,
                description: "Managed heap usage is above the configured unhealthy threshold.",
                data: data));
        }

        if (managedHeapMb >= _options.DegradedMemoryThresholdMb)
        {
            return Task.FromResult(new HealthCheckResult(
                status: HealthStatus.Degraded,
                description: "Managed heap usage is above the configured degraded threshold.",
                data: data));
        }

        return Task.FromResult(HealthCheckResult.Healthy(
            "Managed heap usage is within the expected limits.",
            data));
    }

    private static double BytesToMegabytes(long bytes) => bytes / 1024d / 1024d;
}
