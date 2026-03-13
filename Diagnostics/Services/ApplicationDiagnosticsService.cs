using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using healthCheckC_.NETMaui.Diagnostics.Contracts;
using healthCheckC_.NETMaui.Diagnostics.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace healthCheckC_.NETMaui.Diagnostics.Services;

public sealed class ApplicationDiagnosticsService(
    HealthCheckService healthCheckService,
    IOptions<DiagnosticsOptions> options,
    StartupSnapshot startupSnapshot,
    TimeProvider timeProvider) : IApplicationDiagnosticsService
{
    private readonly HealthCheckService _healthCheckService = healthCheckService;
    private readonly DiagnosticsOptions _options = options.Value;
    private readonly StartupSnapshot _startupSnapshot = startupSnapshot;
    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<DiagnosticsResponse> GetDiagnosticsAsync(CancellationToken cancellationToken = default)
    {
        var healthReport = await _healthCheckService.CheckHealthAsync(cancellationToken);
        var now = _timeProvider.GetUtcNow();

        using var process = Process.GetCurrentProcess();

        return new DiagnosticsResponse(
            Service: _options.ServiceName,
            Version: ResolveVersion(),
            Environment: _startupSnapshot.EnvironmentName,
            MachineName: Environment.MachineName,
            ProcessId: process.Id,
            Framework: RuntimeInformation.FrameworkDescription,
            StartedAtUtc: _startupSnapshot.StartedAtUtc,
            Uptime: now - _startupSnapshot.StartedAtUtc,
            TimestampUtc: now,
            OverallStatus: healthReport.Status.ToString(),
            ResourceUsage: new ResourceUsageResponse(
                WorkingSetMb: Math.Round(process.WorkingSet64 / 1024d / 1024d, 2),
                ManagedHeapMb: Math.Round(GC.GetTotalMemory(forceFullCollection: false) / 1024d / 1024d, 2),
                ThreadCount: process.Threads.Count,
                HandleCount: TryGetHandleCount(process)),
            Checks: healthReport.Entries.Select(MapEntry).ToArray());
    }

    private string ResolveVersion()
    {
        var informationalVersion = Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;

        return string.IsNullOrWhiteSpace(informationalVersion)
            ? _options.ServiceVersion
            : informationalVersion;
    }

    private static DependencyCheckResponse MapEntry(KeyValuePair<string, HealthReportEntry> entry)
    {
        var data = entry.Value.Data.ToDictionary(static item => item.Key, static item => item.Value);

        return new DependencyCheckResponse(
            Name: entry.Key,
            Status: entry.Value.Status.ToString(),
            Description: entry.Value.Description,
            Duration: entry.Value.Duration,
            Data: data);
    }

    private static long TryGetHandleCount(Process process)
    {
        try
        {
            return process.HandleCount;
        }
        catch (PlatformNotSupportedException)
        {
            return -1;
        }
    }
}
