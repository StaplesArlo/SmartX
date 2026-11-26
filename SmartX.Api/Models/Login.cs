namespace SmartX.Api.Models;

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class LoginResponse
{
    public string Token { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "Operator";
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(8);
}