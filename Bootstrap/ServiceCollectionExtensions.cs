using System.Text.Json.Serialization;
using healthCheckC_.NETMaui.Diagnostics.HealthChecks;
using healthCheckC_.NETMaui.Diagnostics.Options;
using healthCheckC_.NETMaui.Diagnostics.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace healthCheckC_.NETMaui.Bootstrap;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationDiagnostics(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        services.AddEndpointsApiExplorer();

        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        });

        services
            .AddOptions<DiagnosticsOptions>()
            .Bind(configuration.GetSection(DiagnosticsOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                options => options.DegradedMemoryThresholdMb <= options.MemoryThresholdMb,
                "Degraded memory threshold must be lower than or equal to the unhealthy threshold.");

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(_ => StartupSnapshot.Create(environment));
        services.AddSingleton<IApplicationDiagnosticsService, ApplicationDiagnosticsService>();

        services
            .AddHealthChecks()
            .AddCheck<SelfHealthCheck>("self", tags: ["live", "ready"])
            .AddCheck<ProcessHealthCheck>("process", failureStatus: HealthStatus.Unhealthy, tags: ["ready"])
            .AddCheck<MemoryHealthCheck>("memory", failureStatus: HealthStatus.Unhealthy, tags: ["ready"]);

        return services;
    }
}
