using System.Text.RegularExpressions;
using SmartX.Api.Data;
using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Endpoints;

public static class SensorEndpoints
{
    private static readonly Regex MacRegex =
        new(@"^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$", RegexOptions.Compiled);
    private static readonly string[] DefaultZones = ["Zone-1", "Zone-2", "Zone-3", "SubZone-A", "SubZone-B"];

    public static void MapSensorEndpoints(this WebApplication app)
    {
        app.MapGet("/api/sensors", (SmartXDataStore store) => Results.Ok(store.Sensors));

        app.MapPost("/api/sensors", (Sensor s, SmartXDataStore store) =>
        {
            if (!MacRegex.IsMatch(s.MacAddress))
                return Results.BadRequest(new { error = "Invalid MAC address format." });

            if (string.IsNullOrWhiteSpace(s.Zone))
                return Results.BadRequest(new { error = "Zone is required." });

            if (s.Category == SensorCategory.Unknown)
                return Results.BadRequest(new { error = "Please select a category." });

            var saved = store.Add(s);
            return Results.Created($"/api/sensors/{saved.SensorID}", saved);
        });

        app.MapPost("/api/sensors/random", (SmartXDataStore store) =>
        {
            var rnd = new Random();
            var mac = string.Join(":",
                Enumerable.Range(0, 6).Select(_ => rnd.Next(0, 256).ToString("X2")));
            var zones = DefaultZones;
            var cats = Enum.GetValues<SensorCategory>()
                           .Where(c => c != SensorCategory.Unknown)
                           .ToArray();

            var s = new Sensor
            {
                MacAddress = mac,
                Zone = zones[rnd.Next(zones.Length)],
                Category = cats[rnd.Next(cats.Length)]
            };
            return Results.Ok(store.Add(s));
        });
    }
}