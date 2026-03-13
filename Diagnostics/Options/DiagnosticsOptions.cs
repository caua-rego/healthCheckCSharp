using System.ComponentModel.DataAnnotations;

namespace healthCheckC_.NETMaui.Diagnostics.Options;

public sealed class DiagnosticsOptions
{
    public const string SectionName = "Diagnostics";

    [Required]
    public string ServiceName { get; init; } = "Diagnostics API";

    [Required]
    public string ServiceVersion { get; init; } = "1.0.0";

    [Range(64, 32768)]
    public int MemoryThresholdMb { get; init; } = 512;

    [Range(32, 32768)]
    public int DegradedMemoryThresholdMb { get; init; } = 384;
}
