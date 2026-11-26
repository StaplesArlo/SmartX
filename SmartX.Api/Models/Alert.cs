using SmartX.Api.Data;

namespace SmartX.Api.Models;

public class Alert
{
    public string Mac { get; set; } = "";
    public string Message { get; set; } = "";
    public AlertSeverity Severity { get; set; } = AlertSeverity.Amber;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}