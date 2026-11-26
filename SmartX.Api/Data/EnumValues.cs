namespace SmartX.Api.Data;

public enum SensorCategory
{
    Temperature,
    Humidity,
    Power,
    WaterQuality,
    GasSmoke,
    InfraredOccupancy,
    Pressure,
    Valve,
    PowerMeter,
    LevelSensor,
    Motion,
    DoorContact,
    SmartLock,
    Camera,
    Vibration,
    Unknown
}

public enum TelemetryType
{
    Float,

    Double,
    Int,
    Bool
}

public enum AlertSeverity
{
    Green,
    Amber,
    Red
}

public enum NodeType
{
    Home,       
    Floor,      
    Zone,       
    Room,       
    Device,     
    Unknown
}