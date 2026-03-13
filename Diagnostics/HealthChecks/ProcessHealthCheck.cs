using System.Diagnostics;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace healthCheckC_.NETMaui.Diagnostics.HealthChecks;

public sealed class ProcessHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        using var currentProcess = Process.GetCurrentProcess();

        if (currentProcess.HasExited)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("The current process has already exited."));
        }

        var data = new Dictionary<string, object?>
        {
            ["processId"] = currentProcess.Id,
            ["threadCount"] = currentProcess.Threads.Count,
            ["workingSetMb"] = Math.Round(currentProcess.WorkingSet64 / 1024d / 1024d, 2),
            ["startTimeUtc"] = currentProcess.StartTime.ToUniversalTime()
        };

        return Task.FromResult(HealthCheckResult.Healthy(
            "The application process is running normally.",
            data));
    }
}
