using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class TelemetryTree
{
    public class TreeNode
    {
        public DateTime Key { get; set; }
        public List<ITelemetryPacket> Packets { get; set; } = [];
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }
        public int Height = 1;

    }

    private TreeNode? _root;
    private readonly Lock _lock = new();

    public int Count()
    {
        lock (_lock) return CountRecursive(_root);
    }

    private static int CountRecursive(TreeNode? node) =>
        node == null ? 0 : 1 + CountRecursive(node.Left) + CountRecursive(node.Right);

    public void Insert(ITelemetryPacket packet)
    {
        lock (_lock) _root = Insert(_root, packet.Timestamp, packet);
    }

    private static TreeNode Insert(TreeNode? node, DateTime key, ITelemetryPacket packet)
    {
        if (node == null)
            return new TreeNode { Key = key, Packets = [packet] };

        var cmp = key.CompareTo(node.Key);
        if (cmp == 0) node.Packets.Add(packet);
        else if (cmp < 0) node.Left = Insert(node.Left, key, packet);
        else node.Right = Insert(node.Right, key, packet);

        UpdateHeight(node);
        return Balance(node);
    }

    // ----- AVL rotations -----
    private static int Height(TreeNode? node) => node?.Height ?? 0;

    private static void UpdateHeight(TreeNode node) =>
        node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));

    private static int BalanceFactor(TreeNode node) => Height(node.Left) - Height(node.Right);

    private static TreeNode RotateRight(TreeNode y)
    {
        var x = y.Left!;
        var t2 = x.Right;

        x.Right = y;
        y.Left = t2;

        UpdateHeight(y);
        UpdateHeight(x);
        return x;
    }

    private static TreeNode RotateLeft(TreeNode x)
    {
        var y = x.Right!;
        var t2 = y.Left;

        y.Left = x;
        x.Right = t2;

        UpdateHeight(x);
        UpdateHeight(y);
        return y;
    }

    private static TreeNode Balance(TreeNode node)
    {
        var bf = BalanceFactor(node);

        // Left heavy
        if (bf > 1)
        {
            if (BalanceFactor(node.Left!) < 0)
                node.Left = RotateLeft(node.Left!);
            return RotateRight(node);
        }

        // Right heavy
        if (bf < -1)
        {
            if (BalanceFactor(node.Right!) > 0)
                node.Right = RotateRight(node.Right!);
            return RotateLeft(node);
        }

        return node;
    }

    // ----- Range query -----
    public List<ITelemetryPacket> RangeQuery(DateTime from, DateTime to, string? sensorId = null)
    {
        var results = new List<ITelemetryPacket>();
        lock (_lock) RangeQueryRecursive(_root, from, to, sensorId, results);
        return results;
    }

    private static void RangeQueryRecursive(
        TreeNode? node, DateTime from, DateTime to,
        string? sensorId, List<ITelemetryPacket> results)
    {
        if (node == null) return;

        // Prune left branch — skip if all keys there are below `from`
        if (node.Key > from)
            RangeQueryRecursive(node.Left, from, to, sensorId, results);

        // Include node if it's within range
        if (node.Key >= from && node.Key <= to)
        {
            foreach (var packet in node.Packets)
            {
                if (sensorId == null || packet.SensorID == sensorId)
                    results.Add(packet);
            }
        }

        if (node.Key < to)
            RangeQueryRecursive(node.Right, from, to, sensorId, results);
    }
}