using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Endpoints;

public static class TelemetryEndpoints
{
    public static void MapTelemetryEndpoints(this WebApplication app)
    {
        app.MapGet("/api/telemetry/recent", (int take, TelemetryStore store) =>
        {
            var items = store.Recent
                .OrderByDescending(p => p.Timestamp)
                .Take(take)
                .Select(p => new Telemetry
                {
                    SensorID = p.SensorID,
                    Value = Convert.ToDouble(p.Value),
                    Unit = p.Unit,
                    Timestamp = p.Timestamp
                })
                .ToList();
            return Results.Ok(items);
        });

        app.MapGet("/api/telemetry/issues", (TelemetryStore store) =>
            Results.Ok(store.Issues.TakeLast(20).ToList()));
    }
}