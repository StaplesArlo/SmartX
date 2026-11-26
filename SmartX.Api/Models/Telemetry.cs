namespace SmartX.Api.Models;

public class Telemetry
{
    public string SensorID { get; set; } = "";
    public double Value { get; set; }
    public string Unit { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}