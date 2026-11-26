using System.Net.Http.Json;
using System.Net.Http.Headers;
using SmartX.Client.Models;

namespace SmartX.Client.Services;

public class ApiClient(HttpClient http)
{
    private readonly HttpClient _http = http;

    // ----- TELEMETRY -----
    public async Task<List<Telemetry>?> GetRecentAsync(int take = 10)
    {
        try { return await _http.GetFromJsonAsync<List<Telemetry>>($"api/telemetry/recent?take={take}"); }
        catch { return null; }
    }

    // ----- SENSORS  -----
    public async Task<List<Sensor>?> GetSensorsAsync()
    {
        try { return await _http.GetFromJsonAsync<List<Sensor>>("api/sensors"); }
        catch { return null; }
    }

    public async Task<(bool ok, string? error)> AddSensorAsync(Sensor s)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/sensors", s);
            return res.IsSuccessStatusCode
                ? (true, null)
                : (false, await res.Content.ReadAsStringAsync());
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    public async Task<Sensor?> RandomSensorAsync()
    {
        try
        {
            var res = await _http.PostAsync("api/sensors/random", null);
            return res.IsSuccessStatusCode
                ? await res.Content.ReadFromJsonAsync<Sensor>()
                : null;
        }
        catch { return null; }
    }

    // ----- UPLOAD  -----
    public async Task<UploadResult?> UploadAsync(string sensorId, Stream content,
                                                 string fileName, string contentType)
    {
        try
        {
            using var form = new MultipartFormDataContent();
            var fileContent = new StreamContent(content);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            form.Add(fileContent, "file", fileName);

            var res = await _http.PostAsync($"api/sensors/{sensorId}/upload", form);
            if (!res.IsSuccessStatusCode) return null;

            return await res.Content.ReadFromJsonAsync<UploadResult>();
        }
        catch { return null; }
    }

    // ----- HIERARCHY -----
    public async Task<Node?> GetHierarchyAsync()
    {
        try { return await _http.GetFromJsonAsync<Node>("api/hierarchy/tree"); }
        catch { return null; }
    }
    // ----- HIERARCHY VALIDATION  -----
    public async Task<TreeValidationResult?> ValidateHierarchyAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<TreeValidationResult>("api/hierarchy/validate");
        }
        catch { return null; }
    }

    // ----- STREAM -----
    public async Task<StreamSnapshot?> GetSnapshotAsync()
    {
        try { return await _http.GetFromJsonAsync<StreamSnapshot>("api/stream/snapshot"); }
        catch { return null; }
    }

    public async Task SearchAsync(string query, string state)
    {
        try
        {
            await _http.GetAsync($"api/stream/search?q={Uri.EscapeDataString(query)}&state={state}");
        }
        catch { }
    }

    public async Task<bool> SendCommandAsync(string mac, string action)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/stream/command", new { mac, action });
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> UndoAsync()
    {
        try
        {
            var res = await _http.PostAsync("api/stream/undo", null);
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<List<Suggestion>?> GetSuggestionsAsync()
    {
        try { return await _http.GetFromJsonAsync<List<Suggestion>>("api/suggestions"); }
        catch { return null; }
    }

    public async Task<TopologyGraph?> GetGraphAsync()
    {
        try { return await _http.GetFromJsonAsync<TopologyGraph>("api/topology/graph"); }
        catch { return null; }
    }

    public async Task<MstResult?> GetMstAsync()
    {
        try { return await _http.GetFromJsonAsync<MstResult>("api/topology/mst"); }
        catch { return null; }
    }

    public async Task<TraversalResult?> GetBfsAsync(string startId)
    {
        try { return await _http.GetFromJsonAsync<TraversalResult>($"api/topology/bfs/{Uri.EscapeDataString(startId)}"); }
        catch { return null; }
    }

    public async Task<TraversalResult?> GetDfsAsync(string startId)
    {
        try { return await _http.GetFromJsonAsync<TraversalResult>($"api/topology/dfs/{Uri.EscapeDataString(startId)}"); }
        catch { return null; }
    }

    public async Task<RangeResult?> GetRangeAsync(DateTime from, DateTime to, string? sensorId)
    {
        try
        {
            var url = $"api/topology/range?from={from:O}&to={to:O}";
            if (!string.IsNullOrWhiteSpace(sensorId))
                url += $"&sensor={Uri.EscapeDataString(sensorId)}";
            return await _http.GetFromJsonAsync<RangeResult>(url);
        }
        catch { return null; }
    }
}

