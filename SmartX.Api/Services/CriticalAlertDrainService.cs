using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class CriticalAlertDrainService : BackgroundService
{
    private readonly SmartXDataStore _data;
    private readonly ILogger<CriticalAlertDrainService> _log;

    public CriticalAlertDrainService(SmartXDataStore data, ILogger<CriticalAlertDrainService> log)
    {
        _data = data;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // 1. Drain ONLY the critical queue (Priority Queue)
            while (_data.CriticalAlertQueue.TryDequeue(out var packet, out var priority))
            {
                _log.LogWarning("[CRITICAL DRAIN] {Sensor} = {Value} {Unit}",
                    packet.SensorID, packet.BoxedValue, packet.Unit);
            }

            // 2. DO NOT DRAIN _data.TelemetryQueue HERE. 
            // Leave it alone so the UI can see it.

            try { await Task.Delay(500, stoppingToken); }
            catch (TaskCanceledException) { break; }
        }
    }
}