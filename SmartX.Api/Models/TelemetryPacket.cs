using SmartX.Api.Data;

namespace SmartX.Api.Models;

public interface ITelemetryPacket
{
    string SensorID { get; }
    string Unit { get; }
    SensorCategory Category { get; }
    DateTime Timestamp { get; }
    object BoxedValue { get; }
    double AsDouble();
}

public readonly struct TelemetryPacket<T>(string sensorId, T value, string unit, SensorCategory category) : ITelemetryPacket where T : struct
{
    public string SensorID { get; } = sensorId ?? "";
    public T Value { get; } = value;
    public string Unit { get; } = unit ?? "";
    public SensorCategory Category { get; } = category;
    public DateTime Timestamp { get; } = DateTime.UtcNow;

    object ITelemetryPacket.BoxedValue => Value;
    double ITelemetryPacket.AsDouble() => Convert.ToDouble(Value);

    public override string ToString() =>
        $"[{Timestamp:HH:mm:ss}] {SensorID} = {Value} {Unit}";
}