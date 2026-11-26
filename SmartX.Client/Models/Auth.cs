namespace SmartX.Client.Models;

public class LoginResponse
{
    public string Token { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "Operator";
}
public class FirebaseResult
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? Email { get; set; }
    public string? Error { get; set; }
}