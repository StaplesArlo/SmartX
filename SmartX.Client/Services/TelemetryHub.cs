using SmartX.Client.Data;
using SmartX.Client.Models;

namespace SmartX.Client.Services;

public class TelemetryHub(ApiClient api)
{
    private readonly ApiClient _api = api;
    private System.Threading.Timer? _timer;
    private const int MaxAlerts = 50;

    // Matches API TelemetryPumpService.WattThreshold
    public const double Threshold = 1500;
    public static bool IsOverThreshold(double v) => v > Threshold;

    public List<Telemetry> Recent { get; private set; } = [];
    public List<Alert> Alerts { get; private set; } = [];
    public DateTime LastUpdate { get; private set; } = DateTime.UtcNow;

    public event Action? OnUpdate;

    public void Start() =>
        _timer ??= new System.Threading.Timer(
            async _ => await PollAsync(),
            null,
            TimeSpan.Zero,
            TimeSpan.FromSeconds(1));

    public void Stop()
    {
        _timer?.Dispose();
        _timer = null;
    }

    private async Task PollAsync()
    {
        try
        {
            var recent = await _api.GetRecentAsync(20);
            if (recent == null) return;

            Recent = recent;
            LastUpdate = DateTime.UtcNow;

            foreach (var p in recent.Where(p => IsOverThreshold(p.Value)))
            {
                // Check if we ALREADY have an alert for this specific device
                var existingAlert = Alerts.FirstOrDefault(a => a.Mac == p.SensorID);

                if (existingAlert != null)
                {
                    // Update the existing alert so it moves to the top and shows the latest value
                    existingAlert.Timestamp = p.Timestamp;
                    existingAlert.Message = $"{p.SensorID} drawing {p.Value:F0} {p.Unit}";
                    existingAlert.Severity = p.Value > 4000 ? AlertSeverity.Red : AlertSeverity.Amber;
                }
                else
                {
                    // First time crossing the threshold — add a brand new alert
                    Alerts.Insert(0, new Alert
                    {
                        Mac = p.SensorID,
                        Message = $"{p.SensorID} drawing {p.Value:F0} {p.Unit}",
                        Severity = p.Value > 4000 ? AlertSeverity.Red : AlertSeverity.Amber,
                        Timestamp = p.Timestamp
                    });
                }
            }

            // Ensure we only keep the top 50 alerts (already in your code)
            if (Alerts.Count > MaxAlerts)
                Alerts = Alerts.Take(MaxAlerts).ToList();

            // Sort alerts by timestamp descending so the most recent is always at the top
            Alerts = Alerts.OrderByDescending(a => a.Timestamp).ToList();

            OnUpdate?.Invoke();
        }
        catch { }
    }
}