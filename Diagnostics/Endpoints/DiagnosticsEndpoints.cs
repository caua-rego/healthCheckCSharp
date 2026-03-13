using healthCheckC_.NETMaui.Diagnostics.Services;

namespace healthCheckC_.NETMaui.Diagnostics.Endpoints;

public static class DiagnosticsEndpoints
{
    public static IEndpointRouteBuilder MapDiagnosticsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup(string.Empty);

        group.MapGet("/", (IApplicationDiagnosticsService diagnostics, CancellationToken cancellationToken) =>
                diagnostics.GetDiagnosticsAsync(cancellationToken))
            .WithName("GetServiceDiagnostics");

        group.MapGet("/diagnostics", (IApplicationDiagnosticsService diagnostics, CancellationToken cancellationToken) =>
                diagnostics.GetDiagnosticsAsync(cancellationToken))
            .WithName("GetDetailedDiagnostics");

        return endpoints;
    }
}
