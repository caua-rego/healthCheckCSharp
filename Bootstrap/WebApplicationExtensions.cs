using healthCheckC_.NETMaui.Diagnostics.Endpoints;
using healthCheckC_.NETMaui.Diagnostics.Writers;

namespace healthCheckC_.NETMaui.Bootstrap;

public static class WebApplicationExtensions
{
    public static WebApplication UseApplicationDiagnostics(this WebApplication app)
    {
        app.MapDiagnosticsEndpoints();

        app.MapHealthChecks("/health/live", HealthEndpointConventions.CreateLivenessOptions());
        app.MapHealthChecks("/health/ready", HealthEndpointConventions.CreateReadinessOptions());

        return app;
    }
}
