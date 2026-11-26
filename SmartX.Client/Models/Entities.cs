using SmartX.Client.Data;
using System.Text.Json.Serialization;

namespace SmartX.Client.Models;

public class Sensor
{
    public string SensorID { get; set; } = "";
    public string MacAddress { get; set; } = "";
    public string Zone { get; set; } = "";
    public SensorCategory Category { get; set; } = SensorCategory.Unknown;
    public string? AttachmentPath { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public string Name => Category.ToString();
}

public class Telemetry
{
    public string SensorID { get; set; } = "";
    public double Value { get; set; }
    public string Unit { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class Alert
{
    public string Mac { get; set; } = "";
    public string Message { get; set; } = "";
    public AlertSeverity Severity { get; set; } = AlertSeverity.Amber;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string CssClass => Severity switch
    {
        AlertSeverity.Red => "alert-red",
        AlertSeverity.Amber => "alert-amber",
        _ => "alert-green"
    };
}

public class Node
{
    public string Name { get; set; } = "";
    public NodeType Type { get; set; } = NodeType.Unknown;
    public List<Node> Children { get; set; } = [];

    [JsonIgnore]
    public Node? Parent { get; set; }
}

public class TopologyNode
{
    public string ID { get; set; } = "";
    public string Label { get; set; } = "";
}

public class TopologyEdge
{
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public double Weight { get; set; }
}

public class TopologyGraph
{
    public List<TopologyNode> Nodes { get; set; } = [];
    public List<TopologyEdge> Edges { get; set; } = [];
}

public class MstResult
{
    public List<TopologyEdge> Edges { get; set; } = [];
    public double TotalWeight { get; set; }
}

public class TraversalResult
{
    public string Start { get; set; } = "";
    public List<string> Order { get; set; } = [];
}

public class RangeResult
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public string? Sensor { get; set; }
    public int Count { get; set; }
    public List<RangePacket> Packets { get; set; } = [];
}

public class RangePacket
{
    public string SensorID { get; set; } = "";
    public object? Value { get; set; }
    public string Unit { get; set; } = "";
    public DateTime Timestamp { get; set; }
}
public class PacketModel
{
    public string SensorID { get; set; } = "";
    public string Category { get; set; } = "";
    public object? Value { get; set; }
    public string Unit { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public int Priority { get; set; }

}

public class UndoModel
{
    public string Mac { get; set; } = "";
    public string SensorID { get; set; } = "";
    public string Action { get; set; } = "";
    public DateTime Timestamp { get; set; }
}

public class AlertModel
{
    public string Mac { get; set; } = "";
    public string Message { get; set; } = "";
    public string Severity { get; set; } = "";
    public DateTime Timestamp { get; set; }
}

public class StreamSnapshot
{
    public List<PacketModel> Queue { get; set; } = [];
    public List<PacketModel> Critical { get; set; } = [];
    public List<string> Disconnected { get; set; } = [];
    public int UndoCount { get; set; }
    public List<UndoModel> UndoPreview { get; set; } = [];
    public List<AlertModel> Alerts { get; set; } = [];
}

public class Suggestion
{
    public string Trigger { get; set; } = "";
    public string Action { get; set; } = "";
    public int Confidence { get; set; }
    public string Reason { get; set; } = "";
}
public record UploadResult(
    string SensorID,
    string FileName,
    string Path,
    long Size,
    int Imported);
public record TreeValidationResult(
    string Node,
    bool Valid,
    int Batches,
    string Message);