using System.Text.Json;
using healthCheckC_.NETMaui.Diagnostics.Contracts;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace healthCheckC_.NETMaui.Diagnostics.Writers;

public static class HealthEndpointConventions
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public static HealthCheckOptions CreateLivenessOptions() =>
        new()
        {
            Predicate = registration => registration.Tags.Contains("live"),
            ResponseWriter = WriteResponseAsync
        };

    public static HealthCheckOptions CreateReadinessOptions() =>
        new()
        {
            Predicate = _ => true,
            ResponseWriter = WriteResponseAsync
        };

    private static async Task WriteResponseAsync(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";

        var response = new HealthReportResponse(
            Status: report.Status.ToString(),
            TotalDuration: report.TotalDuration,
            TimestampUtc: DateTimeOffset.UtcNow,
            Checks: report.Entries.Select(MapEntry).ToArray());

        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            response,
            SerializerOptions,
            context.RequestAborted);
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
}
