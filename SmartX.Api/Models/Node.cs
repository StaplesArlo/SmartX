using System.Text.Json.Serialization;
using SmartX.Api.Data;

namespace SmartX.Api.Models;

public class Node
{
    public string Name { get; set; } = "";
    public NodeType Type { get; set; } = NodeType.Unknown;
    public List<Node> Children { get; set; } = [];

    [JsonIgnore]
    public Node? Parent { get; set; }

    public Node() { }

    public Node(string name)
    {
        Name = name;
    }

    public Node(string name, NodeType type)
    {
        Name = name;
        Type = type;
    }

    // New — sets Parent automatically
    public Node(string name, Node parent)
    {
        Name = name;
        Parent = parent;
        parent.Children.Add(this);
    }

    // New — type + parent
    public Node(string name, NodeType type, Node parent)
    {
        Name = name;
        Type = type;
        Parent = parent;
        parent.Children.Add(this);
    }

    public Node AddChild(Node child)
    {
        child.Parent = this;
        Children.Add(child);
        return child;
    }
}