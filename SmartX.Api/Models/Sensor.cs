using SmartX.Api.Data;
using System.Text.Json.Serialization;

namespace SmartX.Api.Models;

public class Sensor
{
    public string SensorID { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string MacAddress { get; set; } = "";
    public string Zone { get; set; } = "";
    public SensorCategory Category { get; set; } 
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public string? AttachmentPath { get; internal set; }

    [JsonIgnore]
    public string Name => Category.ToString();

}