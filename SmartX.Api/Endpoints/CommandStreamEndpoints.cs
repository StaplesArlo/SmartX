using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Endpoints;

public static class CommandStreamEndpoints
{
    public static void MapCommandStreamEndpoints(this WebApplication app)
    {
        // Snapshot for the UI (poll every 1s)
        app.MapGet("/api/stream/snapshot", (SmartXDataStore d) =>
        {
            var critical = new PriorityQueue<ITelemetryPacket, int>();
            foreach (var (item, pr) in d.CriticalAlertQueue.UnorderedItems)
                critical.Enqueue(item, pr);

            var criticalList = new List<object>();
            while (critical.TryDequeue(out var it, out var pr))
                criticalList.Add(new
                {
                    sensorID = it.SensorID,
                    category = it.Category.ToString(), 
                    value = it.BoxedValue,
                    unit = it.Unit,
                    priority = pr,
                    timestamp = it.Timestamp
                });

            return Results.Ok(new
            {
                queue = d.TelemetryQueue.Select(p => new
                {
                    sensorID = p.SensorID,
                    category = p.Category.ToString(),
                    value = p.BoxedValue,
                    unit = p.Unit,
                    timestamp = p.Timestamp
                }),
                critical = criticalList,
                disconnected = d.DisconnectedNodes,
                undoCount = d.CommandUndoStack.Count,
                undoPreview = d.CommandUndoStack.Take(5).Select(c => new
                {
                    sensorID = c.SensorID,
                    mac = c.Mac,
                    action = c.Action,
                    at = c.At
                }),
                alerts = d.AlertHistory
                    .OrderByDescending(a => a.Timestamp)
                    .Take(20)
                    .Select(a => new
                    {
                        a.Mac,
                        a.Message,
                        severity = a.Severity.ToString(),
                        a.Timestamp
                    })
            });
        });

        app.MapGet("/api/stream/search", (string? q, string? state, SmartXDataStore d) =>
        {
            if (!string.IsNullOrWhiteSpace(q))
                d.SearchLog.Add(new SearchLogEntry(q, DateTime.UtcNow));

            IEnumerable<Sensor> src = d.DeviceRegistry.Values;
            if (!string.IsNullOrWhiteSpace(q))
                src = src.Where(s =>
                    s.MacAddress.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    s.Zone.Contains(q, StringComparison.OrdinalIgnoreCase));
            if (state == "disconnected")
                src = src.Where(s => d.DisconnectedNodes.Contains(s.MacAddress));
            if (state == "connected")
                src = src.Where(s => !d.DisconnectedNodes.Contains(s.MacAddress));
            return Results.Ok(src.ToList());
        });

        app.MapPost("/api/stream/command", (CommandRequest req, SmartXDataStore d) =>
        {
            var sensor = d.DeviceRegistry.Values.FirstOrDefault(s =>
                s.MacAddress.Equals(req.Mac, StringComparison.OrdinalIgnoreCase) ||
                s.SensorID.Equals(req.Mac, StringComparison.OrdinalIgnoreCase));

            if (sensor == null)
                return Results.NotFound();

            var rec = new CommandRecord(sensor.MacAddress, req.Action, DateTime.UtcNow)
            {
                SensorID = sensor.Category.ToString()
            };
            d.CommandUndoStack.Push(rec);
            d.CommandLog.Add(new CommandLogEntry(sensor.MacAddress, req.Action, DateTime.UtcNow));

            return Results.Ok(new { issued = true, undoStackSize = d.CommandUndoStack.Count });
        });

        app.MapPost("/api/stream/undo", (SmartXDataStore d) =>
        {
            if (d.CommandUndoStack.Count == 0)
                return Results.Ok(new { undone = false, message = "Nothing to undo" });

            var c = d.CommandUndoStack.Pop();
            return Results.Ok(new { undone = true, command = c.Action, mac = c.Mac, at = c.At });
        });
    }

    public record CommandRequest(string Mac, string Action);
}