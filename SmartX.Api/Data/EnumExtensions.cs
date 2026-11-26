namespace SmartX.Api.Data;

public static class EnumExtensions
{
    public static string ToDisplayName(this SensorCategory c) => c switch
    {
        SensorCategory.Temperature => "Temperature",
        SensorCategory.Humidity => "Humidity",
        SensorCategory.WaterQuality => "Water Quality",
        SensorCategory.GasSmoke => "Gas / Smoke",
        SensorCategory.InfraredOccupancy => "Infrared Occupancy",
        SensorCategory.Pressure => "Pressure",
        SensorCategory.PowerMeter => "Power Meter",
        SensorCategory.LevelSensor => "Level Sensor",
        SensorCategory.Motion => "Motion",
        SensorCategory.DoorContact => "Door Contact",
        SensorCategory.SmartLock => "Smart Lock",
        SensorCategory.Camera => "Camera",
        SensorCategory.Vibration => "Vibration",
        _ => "Unknown"
    };

    public static string ToCss(this AlertSeverity s) => s switch
    {
        AlertSeverity.Red => "alert-red",
        AlertSeverity.Amber => "alert-amber",
        _ => "alert-green"
    };

    public static string ToIcon(this AlertSeverity s) => s switch
    {
        AlertSeverity.Red => "🔴",
        AlertSeverity.Amber => "🟠",
        _ => "🟢"
    };
}