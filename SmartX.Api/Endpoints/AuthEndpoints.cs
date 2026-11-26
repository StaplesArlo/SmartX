using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace SmartX.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/auth/login", async (
            LoginRequest req,
            IHttpClientFactory httpFactory,
            IConfiguration cfg) =>
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return Results.BadRequest(new { error = "Email and password required." });

            var apiKey = cfg["Firebase:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                return Results.Problem("Firebase API key not configured.");

            try
            {
                var http = httpFactory.CreateClient();
                var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={apiKey}";
                var body = new { email = req.Email, password = req.Password, returnSecureToken = true };

                var res = await http.PostAsJsonAsync(url, body);
                if (!res.IsSuccessStatusCode)
                {
                    Console.WriteLine("[Auth] Firebase rejected credentials.");
                    return Results.Unauthorized();
                }

                var data = await res.Content.ReadFromJsonAsync<FirebaseResponse>();
                if (data?.IDToken == null) return Results.Unauthorized();

                return Results.Ok(new LoginResponse(data.IDToken, data.Email ?? req.Email, "Operator"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Auth] Error: {ex.Message}");
                return Results.Problem("Authentication failed.");
            }
        });
    }

    public record LoginRequest(string Email, string Password);
    public record LoginResponse(string Token, string Email, string Role);

    private class FirebaseResponse
    {
        [JsonPropertyName("idToken")] public string? IDToken { get; set; }
        [JsonPropertyName("email")] public string? Email { get; set; }
        [JsonPropertyName("localId")] public string? LocalID { get; set; }
    }
}