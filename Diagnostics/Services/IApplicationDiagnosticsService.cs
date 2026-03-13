using healthCheckC_.NETMaui.Diagnostics.Contracts;

namespace healthCheckC_.NETMaui.Diagnostics.Services;

public interface IApplicationDiagnosticsService
{
    Task<DiagnosticsResponse> GetDiagnosticsAsync(CancellationToken cancellationToken = default);
}
