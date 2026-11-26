using SmartX.Api.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartX.Api.Services;

public class SmartXDataStore
{
    // =========== PART 2 ==========//
    private readonly List<Sensor> _sensors = [];
    public IReadOnlyList<Sensor> Sensors => _sensors;
    public Queue<ITelemetryPacket> TelemetryQueue { get; } = new();
    public PriorityQueue<ITelemetryPacket, int> CriticalAlertQueue { get; } = new();
    public Stack<CommandRecord> CommandUndoStack { get; } = new();
    public Dictionary<string, Sensor> DeviceRegistry { get; } = new(StringComparer.OrdinalIgnoreCase);
    public SortedDictionary<DateTime, List<ITelemetryPacket>> SensorTimeline { get; } = [];
    public HashSet<string> DisconnectedNodes { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> ActiveErrorStates { get; } = []; 
    public List<SearchLogEntry> SearchLog { get; } = [];
    public List<CommandLogEntry> CommandLog { get; } = [];
    public List<Alert> AlertHistory { get; } = [];

    public const int TelemetryQueueCap = 100;

    // =========== PART 3  - Graph  + Tree Structure ==========//
    public TelemetryTree TelemetryTree { get; } = new(); 
    public MeshGraph MeshGraph { get; } = new();        

    // ----- Sensor API -----
    public Sensor Add(Sensor sensor)
    {
        if (string.IsNullOrEmpty(sensor.SensorID))
            sensor.SensorID = Guid.NewGuid().ToString("N")[..8];

        sensor.RegisteredAt = DateTime.UtcNow;
        _sensors.Add(sensor);
        DeviceRegistry[sensor.MacAddress] = sensor;
        return sensor;
    }

    public Sensor? Get(string id) =>
        _sensors.FirstOrDefault(s => s.SensorID == id);

    public void LoadFromJson(string path, JsonSerializerOptions? options = null)
    {
        if (!File.Exists(path)) return;

        var opts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };
        opts.Converters.Add(new JsonStringEnumConverter());

        var json = File.ReadAllText(path);
        var doc = JsonSerializer.Deserialize<Dictionary<string, List<Sensor>>>(json, opts);

        if (doc != null && doc.TryGetValue("sensors", out var list))
        {
            _sensors.Clear();
            DeviceRegistry.Clear();
            foreach (var s in list)
            {
                _sensors.Add(s);
                DeviceRegistry[s.MacAddress] = s;
            }
        }
    }
}


public record CommandRecord(string Mac, string Action, DateTime At)
{
    public string SensorID { get; init; } = "";
}
public record SearchLogEntry(string Query, DateTime At);
public record CommandLogEntry(string Mac, string Action, DateTime At);