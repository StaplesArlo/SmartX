using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class MeshGraph
{
    public record Edge(string From, string To, double Weight);

    private readonly Dictionary<string, List<Edge>> _adjacency = new(StringComparer.OrdinalIgnoreCase);

    // ----- Node / Edge management -----
    public void AddNode(string nodeId)
    {
        if (!_adjacency.ContainsKey(nodeId))
            _adjacency[nodeId] = new List<Edge>();
    }

    public void AddEdge(string from, string to, double weight)
    {
        // Ensure both nodes exist
        AddNode(from);
        AddNode(to);

        // Undirected graph: add both directions, avoiding duplicates
        if (!_adjacency[from].Any(e => e.To.Equals(to, StringComparison.OrdinalIgnoreCase)))
            _adjacency[from].Add(new Edge(from, to, weight));

        if (!_adjacency[to].Any(e => e.To.Equals(from, StringComparison.OrdinalIgnoreCase)))
            _adjacency[to].Add(new Edge(to, from, weight));
    }

    // ----- Enumeration -----
    public IReadOnlyCollection<string> Nodes => _adjacency.Keys;
    public int NodeCount => _adjacency.Count;

    public IEnumerable<Edge> AllEdges()
    {
        var seen = new HashSet<(string, string)>();
        foreach (var list in _adjacency.Values)
        {
            foreach (var edge in list)
            {
                var key = string.CompareOrdinal(edge.From, edge.To) < 0
                    ? (edge.From, edge.To)
                    : (edge.To, edge.From);

                if (seen.Add(key))
                    yield return edge;
            }
        }
    }

    public IReadOnlyList<Edge> Neighbours(string nodeId) =>
        _adjacency.TryGetValue(nodeId, out var list)
            ? list
            : Array.Empty<Edge>();

    // ----- Breadth-First Search -----
    public List<string> Bfs(string start)
    {
        var visited = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var queue = new Queue<string>();

        if (!_adjacency.ContainsKey(start)) return visited;

        queue.Enqueue(start);
        seen.Add(start);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            visited.Add(node);

            foreach (var edge in _adjacency[node])
            {
                if (seen.Add(edge.To))
                    queue.Enqueue(edge.To);
            }
        }

        return visited;
    }

    // ----- Depth-First Search -----
    public List<string> Dfs(string start)
    {
        var visited = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (_adjacency.ContainsKey(start))
            DfsRecursive(start, seen, visited);

        return visited;
    }

    private void DfsRecursive(string node, HashSet<string> seen, List<string> visited)
    {
        if (!seen.Add(node)) return;
        visited.Add(node);

        if (!_adjacency.ContainsKey(node)) return;

        foreach (var edge in _adjacency[node])
            DfsRecursive(edge.To, seen, visited);
    }

    // ----- Prim's Minimum Spanning Tree -----
    public List<Edge> PrimMst(string startNode)
    {
        var result = new List<Edge>();
        if (!_adjacency.ContainsKey(startNode)) return result;

        var inTree = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { startNode };
        var candidates = new List<Edge>(_adjacency[startNode]);

        while (inTree.Count < _adjacency.Count)
        {
            var best = candidates
                .Where(e => !inTree.Contains(e.To))
                .OrderBy(e => e.Weight)
                .FirstOrDefault();
            // If no valid edge is found, the graph is disconnected
            if (best == null) break; 

            result.Add(best);
            inTree.Add(best.To);
            candidates.AddRange(_adjacency[best.To]);
        }

        return result;
    }
}