using SmartX.Api.Endpoints;
using SmartX.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// === CORS ===
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// === HTTP Clients - Firebase ===
builder.Services.AddHttpClient();

// === Antiforgery Services - For IFormFile Endpoints ===
builder.Services.AddAntiforgery();

// === Application Services ===
builder.Services.AddSingleton<SmartXDataStore>();
builder.Services.AddSingleton<TelemetryStore>();
builder.Services.AddSingleton<HierarchyValidator>();
builder.Services.AddHostedService<TelemetryPumpService>();
builder.Services.AddHostedService<CriticalAlertDrainService>();

// === Swagger ===
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// === Seed Sensors ===
using (var scope = app.Services.CreateScope())
{
    var store = scope.ServiceProvider.GetRequiredService<SmartXDataStore>();
    var path = Path.Combine(app.Environment.ContentRootPath, "data", "SampleSensors.json");
    store.LoadFromJson(path);
}

// === Middleware Pipeline ===
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAntiforgery();

// === Endpoints ===
app.MapGet("/", () => Results.Ok(new { status = "Smart-X API live", time = DateTime.UtcNow }));
app.MapAuthEndpoints();
app.MapSensorEndpoints();
app.MapTelemetryEndpoints();
app.MapUploadEndpoints();
app.MapHierarchyEndpoints();
app.MapCommandStreamEndpoints();
app.MapPredictiveEndpoints();
app.MapTopologyEndpoints();

app.Run();