using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class TelemetryPumpService(
    TelemetryStore telemetryStore,
    SmartXDataStore data,
    HierarchyValidator validator,
    ILogger<TelemetryPumpService> log) : BackgroundService
{
    private readonly TelemetryStore _telemetryStore = telemetryStore;
    private readonly SmartXDataStore _data = data;
    private readonly HierarchyValidator _validator = validator;
    private readonly ILogger<TelemetryPumpService> _log = log;
    private readonly Random _rnd = new();
    private readonly Dictionary<string, List<float>> _pendingBatches = new(StringComparer.OrdinalIgnoreCase);

    private const int BatchSize = 10;
    private const double WattThreshold = 1500;
    private const int CriticalPriority = 100;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(500, stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            try { Tick(); }
            catch (Exception ex) { _log.LogError(ex, "Telemetry pump tick failed"); }
            try { await Task.Delay(1000, stoppingToken); }
            catch (TaskCanceledException) { break; }
        }
    }

    private void Tick()
    {
        var sensors = _data.Sensors;
        if (sensors.Count == 0) return;

        var sensor = sensors[_rnd.Next(sensors.Count)];


        ITelemetryPacket packet = sensor.Category switch
        {
            SensorCategory.Power or SensorCategory.PowerMeter =>
                new TelemetryPacket<int>(sensor.SensorID, _rnd.Next(400, 2000), "W", sensor.Category),

            SensorCategory.Valve or SensorCategory.SmartLock =>
                new TelemetryPacket<bool>(sensor.SensorID, _rnd.Next(2) == 1, "state", sensor.Category),

            SensorCategory.Temperature =>
                new TelemetryPacket<double>(sensor.SensorID, Math.Round(_rnd.NextDouble() * 10 + 20, 2), "°C", sensor.Category),

            SensorCategory.Humidity =>
                new TelemetryPacket<int>(sensor.SensorID, _rnd.Next(30, 80), "%", sensor.Category),

            _ =>
                new TelemetryPacket<double>(sensor.SensorID, Math.Round(_rnd.NextDouble() * 100, 2), "", sensor.Category)
        };
        // First In First Out principle for the telemetry queue
        _data.TelemetryQueue.Enqueue(packet);
        while (_data.TelemetryQueue.Count > SmartXDataStore.TelemetryQueueCap)
            _data.TelemetryQueue.Dequeue();

        // Critical bypass
        if (packet is { Unit: "W" } && packet.AsDouble() > WattThreshold)
        {
            _data.CriticalAlertQueue.Enqueue(packet, CriticalPriority);
            _data.AlertHistory.Add(new Alert
            {
                Mac = sensor.MacAddress,
                Message = $"Power spike on {sensor.SensorID}: {packet.AsDouble():F0} W",
                Severity = AlertSeverity.Red,
                Timestamp = packet.Timestamp
            });

            // PART 3: Track active error states in the HashSet
            var errorCode = $"POWER_OVERLOAD_{sensor.Zone}";
            if (_data.ActiveErrorStates.Add(errorCode))
            {
                _log.LogWarning("[NEW ERROR STATE] {Error} in zone {Zone}", errorCode, sensor.Zone);
            }
        }

        // Timeline
        if (!_data.SensorTimeline.TryGetValue(packet.Timestamp, out var bucket))
        {
            bucket = [];
            _data.SensorTimeline[packet.Timestamp] = bucket;
        }
        bucket.Add(packet);

        // Disconnect simulation → HashSet dedupe
        if (_rnd.Next(100) < 3)
        {
            if (_data.DisconnectedNodes.Add(sensor.MacAddress))
            {
                _data.AlertHistory.Add(new Alert
                {
                    Mac = sensor.MacAddress,
                    Message = $"{sensor.SensorID} disconnected",
                    Severity = AlertSeverity.Amber,
                    Timestamp = DateTime.UtcNow
                });
            }
            else if (_rnd.Next(2) == 0)
            {
                _data.DisconnectedNodes.Remove(sensor.MacAddress); // reconnect
            }
        }

        // Feed the Binary Search Tree
        _data.TelemetryTree.Insert(packet);

        // Simulate Mesh Graph edges
        // Connect this sensor to a random other sensor with a simulated weight
        if (sensors.Count > 1)
        {
            var neighbour = sensors[_rnd.Next(sensors.Count)];
            if (neighbour.SensorID != sensor.SensorID)
            {
                var weight = Math.Round(_rnd.NextDouble() * 5 + 1, 2);
                _data.MeshGraph.AddEdge(sensor.SensorID, neighbour.SensorID, weight);
            }
        }

        // Batches for the jagged array (real data, not random)
        if (!_pendingBatches.TryGetValue(sensor.SensorID, out var buf))
        {
            buf = [];
            _pendingBatches[sensor.SensorID] = buf;
        }
        buf.Add((float)packet.AsDouble());
        if (buf.Count >= BatchSize)
        {
            _validator.AppendBatch(buf);
            _pendingBatches[sensor.SensorID] = [];
        }

        
        _telemetryStore.Add(new TelemetryPacket<double>(packet.SensorID, packet.AsDouble(), packet.Unit, packet.Category));
        if (packet is { Unit: "W" } && packet.AsDouble() > WattThreshold)
            _telemetryStore.ReportIssue($"Over threshold: {sensor.SensorID} = {packet.AsDouble():F0} W");
    }
}