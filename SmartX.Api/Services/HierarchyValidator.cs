using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class HierarchyValidator
{
    private readonly List<float[]> _rawBatches = new();
    private const int MaxDepth = 5;

    public float[][] RawBatches => _rawBatches.ToArray();

    public void AppendBatch(IEnumerable<float> values)
    {
        var arr = values.ToArray();
        if (arr.Length == 0) return;
        _rawBatches.Add(arr);
        while (_rawBatches.Count > 20) _rawBatches.RemoveAt(0);
    }

    public bool Validate(Node? n, int depth = 0)
    {
        if (n == null) return false;
        if (depth > MaxDepth) return false;

        // Duplicate children by name = config error
        if (n.Children.GroupBy(c => c.Name).Any(g => g.Count() > 1))
            return false;

        if (n.Parent == null)
            return n.Type == NodeType.Home && n.Children.Count > 0;

        return Validate(n.Parent, depth + 1);
    }

    public static Node BuildFakeTree()
    {
        var facility = new Node("Facility A", NodeType.Home);
        var zone1 = new Node("Zone 1", NodeType.Zone, facility);
        var subZoneB = new Node("SubZone B", NodeType.Room, zone1);
        return new Node("Node-01", NodeType.Device, subZoneB);
    }
}