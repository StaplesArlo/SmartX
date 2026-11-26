using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class TelemetryStore
{
    private readonly List<TelemetryPacket<double>> _recent = [];
    private readonly List<string> _issues = [];
    private const int MaxRecent = 100;

    public IReadOnlyList<TelemetryPacket<double>> Recent => _recent;
    public IReadOnlyList<string> Issues => _issues;

    public void Add(TelemetryPacket<double> packet)
    {
        _recent.Add(packet);
        if (_recent.Count > MaxRecent)
            _recent.RemoveAt(0);
    }

    public void ReportIssue(string message)
    {
        _issues.Add(message);
        if (_issues.Count > 100)
            _issues.RemoveAt(0);
    }
}