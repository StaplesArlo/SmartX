using SmartX.Api.Services;

namespace SmartX.Api.Endpoints;

public static class TopologyEndpoints
{
    public static void MapTopologyEndpoints(this WebApplication app)
    {
        // ----- Graph JSON (for the UI) -----
        app.MapGet("/api/topology/graph", (SmartXDataStore d) =>
        {
            var nodes = d.MeshGraph.Nodes.Select(id => new
            {
                id,
                label = d.DeviceRegistry.Values
                    .FirstOrDefault(s => s.SensorID == id)?.Name.ToString() ?? id
            });

            var edges = d.MeshGraph.AllEdges().Select(e => new
            {
                from = e.From,
                to = e.To,
                weight = e.Weight
            });

            return Results.Ok(new { nodes, edges });
        });

        // ----- BFS Traversal -----
        app.MapGet("/api/topology/bfs/{startId}", (string startId, SmartXDataStore d) =>
        {
            var order = d.MeshGraph.Bfs(startId);
            return Results.Ok(new { start = startId, order });
        });

        // ----- DFS Traversal -----
        app.MapGet("/api/topology/dfs/{startId}", (string startId, SmartXDataStore d) =>
        {
            var order = d.MeshGraph.Dfs(startId);
            return Results.Ok(new { start = startId, order });
        });

        // ----- Prim's MST -----
        app.MapGet("/api/topology/mst", (SmartXDataStore d) =>
        {
            if (!d.MeshGraph.Nodes.Any())
                return Results.Ok(new { edges = new object[0], totalWeight = 0.0 });

            var start = d.MeshGraph.Nodes.First();
            var edges = d.MeshGraph.PrimMst(start);

            return Results.Ok(new
            {
                edges = edges.Select(e => new { from = e.From, to = e.To, weight = e.Weight }),
                totalWeight = edges.Sum(e => e.Weight)
            });
        });

        // ----- BST Range Query -----
        app.MapGet("/api/topology/range", (DateTime? from, DateTime? to, string? sensor, SmartXDataStore d) =>
        {
            var start = from ?? DateTime.UtcNow.AddMinutes(-5);
            var end = to ?? DateTime.UtcNow;

            var packets = d.TelemetryTree.RangeQuery(start, end, sensor);

            return Results.Ok(new
            {
                from = start,
                to = end,
                sensor,
                count = packets.Count,
                packets = packets
                    .OrderBy(p => p.Timestamp)
                    .Take(100)
                    .Select(p => new
                    {
                        sensorID = p.SensorID,
                        value = p.BoxedValue,
                        unit = p.Unit,
                        timestamp = p.Timestamp
                    })
            });
        });

        // ----- Tree Stats (for testing) -----
        app.MapGet("/api/topology/tree-stats", (SmartXDataStore d) => Results.Ok(new
        {
            totalPackets = d.TelemetryTree.Count(),
            graphNodes = d.MeshGraph.NodeCount
        }));
    }
}