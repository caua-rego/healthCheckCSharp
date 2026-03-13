namespace healthCheckC_.NETMaui.Diagnostics.Services;

public sealed record StartupSnapshot(DateTimeOffset StartedAtUtc, string EnvironmentName)
{
    public static StartupSnapshot Create(IWebHostEnvironment environment) =>
        new(DateTimeOffset.UtcNow, environment.EnvironmentName);
}
