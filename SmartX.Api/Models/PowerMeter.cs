namespace SmartX.Api.Models;

public struct PowerMeter(int watts, string mac = "")
{
    public int Watts { get; set; } = watts;
    public string Mac { get; set; } = mac;

    // Arithmetic
    public static PowerMeter operator +(PowerMeter a, PowerMeter b)
        => new(a.Watts + b.Watts, $"{a.Mac}+{b.Mac}");
    public static PowerMeter operator -(PowerMeter a, PowerMeter b)
        => new(a.Watts - b.Watts, $"{a.Mac}-{b.Mac}");

    // Comparison
    public static bool operator >(PowerMeter a, PowerMeter b) => a.Watts > b.Watts;
    public static bool operator <(PowerMeter a, PowerMeter b) => a.Watts < b.Watts;
    public static bool operator >=(PowerMeter a, PowerMeter b) => a.Watts >= b.Watts;
    public static bool operator <=(PowerMeter a, PowerMeter b) => a.Watts <= b.Watts;
    public static bool operator ==(PowerMeter a, PowerMeter b) => a.Watts == b.Watts;
    public static bool operator !=(PowerMeter a, PowerMeter b) => a.Watts != b.Watts;

    // Convenience: meter vs raw number
    public static bool operator >(PowerMeter a, int v) => a.Watts > v;
    public static bool operator <(PowerMeter a, int v) => a.Watts < v;
    public static bool operator >=(PowerMeter a, int v) => a.Watts >= v;
    public static bool operator <=(PowerMeter a, int v) => a.Watts <= v;

    public override readonly bool Equals(object? obj) => obj is PowerMeter p && p.Watts == Watts;
    public override readonly int GetHashCode() => Watts.GetHashCode();
    public override readonly string ToString() => $"{Watts} W";
}