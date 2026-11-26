using SmartX.Api.Data;
using SmartX.Api.Services;

namespace SmartX.Api.Endpoints;

public static class UploadEndpoints
{
    public static void MapUploadEndpoints(this WebApplication app)
    {
        app.MapPost("/api/sensors/{id}/upload",
            async (string id, IFormFile file, SmartXDataStore store) =>
            {
                if (file == null || file.Length == 0)
                    return Results.BadRequest(new { error = "No file uploaded." });

                if (file.Length > 5 * 1024 * 1024)
                    return Results.BadRequest(new { error = "Max file size 5 MB." });

                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                var allowed = new[] { ".txt", ".log", ".json", ".csv", ".png", ".jpg", ".pdf" };
                if (!allowed.Contains(ext))
                    return Results.BadRequest(new { error = $"File type {ext} not allowed." });

                var sensor = store.Get(id);
                if (sensor == null) return Results.NotFound();

                // Use a safe directory path
                var baseUploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                Directory.CreateDirectory(baseUploadDir);

                var dir = Path.Combine(baseUploadDir, id);
                Directory.CreateDirectory(dir);

                var safeName = Path.GetFileName(file.FileName);
                var path = Path.Combine(dir, safeName);

                await using var fs = File.Create(path);
                await file.CopyToAsync(fs);

                sensor.AttachmentPath = path;

                // Parse text-based files
                int imported = 0;
                if (ext is ".txt" or ".csv" or ".log")
                {
                    var macRegex = new System.Text.RegularExpressions.Regex(
                        @"^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$");
                    using var reader = new StreamReader(path);
                    string? line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var parts = line.Split(',');
                        if (parts.Length >= 2 && macRegex.IsMatch(parts[0].Trim()))
                        {
                            store.Add(new SmartX.Api.Models.Sensor
                            {
                                MacAddress = parts[0].Trim(),
                                Zone = parts.Length > 1 ? parts[1].Trim() : "Imported",
                                Category = SensorCategory.Temperature
                            });
                            imported++;
                        }
                    }
                }

                return Results.Ok(new
                {
                    sensorId = id,
                    fileName = safeName,
                    path,
                    size = file.Length,
                    imported
                });
            })
            .DisableAntiforgery(); 
    }
}