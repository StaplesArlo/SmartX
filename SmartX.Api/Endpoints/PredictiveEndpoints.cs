using SmartX.Api.Data;
using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Endpoints;

public static class PredictiveEndpoints
{
    public static void MapPredictiveEndpoints(this WebApplication app)
    {
        app.MapGet("/api/suggestions", (SmartXDataStore d) =>
        {
            var suggestions = new List<object>();
            var now = DateTime.UtcNow;

            // 1. LEARNED PATTERN (search -> command correlation)
            var learned = from s in d.SearchLog
                          from c in d.CommandLog
                          where (c.At - s.At).TotalSeconds is >= 0 and <= 60
                          group c by new { s.Query, c.Action } into g
                          where g.Count() >= 3
                          orderby g.Count() descending
                          select new
                          {
                              trigger = g.Key.Query,
                              action = g.Key.Action,
                              confidence = Math.Min(100, g.Count() * 25),
                              reason = $"You issued '{g.Key.Action}' after searching '{g.Key.Query}' {g.Count()} times."
                          };
            suggestions.AddRange(learned.Take(3));

            // 2. DISCONNECT ALERTS (proactive)
            foreach (var mac in d.DisconnectedNodes)
            {
                if (d.DeviceRegistry.TryGetValue(mac, out var s))
                {
                    suggestions.Add(new
                    {
                        trigger = mac,
                        action = $"Investigate {s.Category}",
                        confidence = 100,
                        reason = $"{s.Category} in {s.Zone} is disconnected."
                    });
                }
            }

            // 3. POWER SPIKE ADVISORY (last 5 min of alerts)
            var recentSpikes = d.AlertHistory
                .Where(a => a.Severity == AlertSeverity.Red
                         && a.Message.Contains("Power spike")
                         && (now - a.Timestamp).TotalMinutes <= 5)
                .GroupBy(a => a.Mac)
                .Where(g => g.Count() >= 2);

            foreach (var g in recentSpikes)
            {
                if (d.DeviceRegistry.TryGetValue(g.Key, out var s))
                {
                    suggestions.Add(new
                    {
                        trigger = g.Key,
                        action = $"Reduce load on {s.Category}",
                        confidence = Math.Min(100, g.Count() * 30),
                        reason = $"{s.Category} produced {g.Count()} power spikes in the last 5 minutes."
                    });
                }
            }

            // 4. ZONE-WIDE FAULT DETECTOR (2+ disconnects in same zone)
            var zoneFaults = d.DisconnectedNodes
                .Select(mac => d.DeviceRegistry.TryGetValue(mac, out var s) ? s.Zone : null)
                .Where(z => z != null)
                .GroupBy(z => z!)
                .Where(g => g.Count() >= 2);

            foreach (var g in zoneFaults)
            {
                suggestions.Add(new
                {
                    trigger = g.Key,
                    action = $"Investigate {g.Key}",
                    confidence = Math.Min(100, g.Count() * 30),
                    reason = $"{g.Count()} devices are disconnected in {g.Key} — possible zone-wide gateway fault."
                });
            }

            // 5. SENSOR SILENCE DETECTOR (no telemetry in 30+ seconds)
            foreach (var sensor in d.Sensors)
            {
                // Skip if already reported as disconnected
                if (d.DisconnectedNodes.Contains(sensor.MacAddress)) continue;

                // Look at the timeline for this sensor's last packet
                var lastPacket = d.SensorTimeline
                    .SelectMany(kvp => kvp.Value)
                    .Where(p => p.SensorID == sensor.SensorID)
                    .OrderByDescending(p => p.Timestamp)
                    .FirstOrDefault();

                if (lastPacket == null)
                {
                    continue;
                }

                var silenceSeconds = (now - lastPacket.Timestamp).TotalSeconds;
                if (silenceSeconds >= 30)
                {
                    suggestions.Add(new
                    {
                        trigger = sensor.SensorID,
                        action = $"Check {sensor.Category}",
                        confidence = (int)Math.Min(100, silenceSeconds),
                        reason = $"{sensor.Category} in {sensor.Zone} hasn't reported in {silenceSeconds:F0} seconds (silent failure?)."
                    });
                }
            }

            // 6. COMMAND FREQUENCY WARNING (same command 3+ times in 10 min)
            var repeatedCommands = d.CommandLog
                .Where(c => (now - c.At).TotalMinutes <= 10)
                .GroupBy(c => new { c.Mac, c.Action })
                .Where(g => g.Count() >= 3);

            foreach (var g in repeatedCommands)
            {
                if (d.DeviceRegistry.TryGetValue(g.Key.Mac, out var s))
                {
                    suggestions.Add(new
                    {
                        trigger = g.Key.Mac,
                        action = $"Review {g.Key.Action}",
                        confidence = Math.Min(100, g.Count() * 25),
                        reason = $"You've sent '{g.Key.Action}' to {s.Category} {g.Count()} times in the last 10 minutes — is it working?"
                    });
                }
            }

            // 7. ANOMALY DETECTION via BST Range Query (last 5 min vs prev 5 min)

            var windowEnd = now;
            var windowStart = now.AddMinutes(-5);
            var prevStart = now.AddMinutes(-10);

            var recent = d.TelemetryTree.RangeQuery(windowStart, windowEnd);
            var previous = d.TelemetryTree.RangeQuery(prevStart, windowStart);

            // Compare per-sensor average
            var recentBySensor = recent
                .GroupBy(p => p.SensorID)
                .ToDictionary(g => g.Key, g => g.Average(p => p.AsDouble()));
            var previousBySensor = previous
                .GroupBy(p => p.SensorID)
                .ToDictionary(g => g.Key, g => g.Average(p => p.AsDouble()));

            foreach (var kvp in recentBySensor)
            {
                if (!previousBySensor.TryGetValue(kvp.Key, out var prevAvg) || prevAvg < 0.01) continue;

                var recentAvg = kvp.Value;
                var ratio = recentAvg / prevAvg;

                if (ratio >= 2.0) 
                {
                    if (d.DeviceRegistry.Values.FirstOrDefault(s => s.SensorID == kvp.Key) is { } s)
                    {
                        suggestions.Add(new
                        {
                            trigger = kvp.Key,
                            action = $"Check {s.Category}",
                            confidence = (int)Math.Min(100, ratio * 30),
                            reason = $"{s.Category} readings are {ratio:F1}× higher than the previous 5 minutes ({recentAvg:F1} vs {prevAvg:F1})."
                        });
                    }
                }
            }

            return Results.Ok(suggestions.Take(8).ToList());
        });
    }
}