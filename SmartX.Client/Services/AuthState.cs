using Microsoft.JSInterop;
using SmartX.Client.Models;

namespace SmartX.Client.Services;

public class AuthState(IJSRuntime js)
{
    private readonly IJSRuntime _js = js;

    public string? Email { get; private set; }
    public string? Token { get; private set; }
    public string? LastError { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

    // Fires whenever the auth state changes — subscribed to by NavMenu
    public event Action? OnStateChange;

    public async Task<bool> LoginAsync(string email, string password)
    {
        try
        {
            var result = await _js.InvokeAsync<FirebaseResult>(
                "smartxFirebase.signIn", email, password);

            if (result?.Success != true)
            {
                LastError = result?.Error ?? "Unknown error";
                return false;
            }

            Token = result.Token;
            Email = result.Email;
            LastError = null;
            OnStateChange?.Invoke();   // ← notify subscribers
            return true;
        }
        catch (JSException jsEx)
        {
            LastError = $"JS interop failed: {jsEx.Message}";
            return false;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public async Task<bool> RegisterAsync(string email, string password)
    {
        try
        {
            var result = await _js.InvokeAsync<FirebaseResult>(
                "smartxFirebase.register", email, password);
            if (result?.Success != true)
            {
                LastError = result?.Error ?? "Unknown error";
                return false;
            }
            Token = result.Token;
            Email = result.Email;
            LastError = null;
            OnStateChange?.Invoke();   // ← notify subscribers
            return true;
        }
        catch (JSException jsEx)
        {
            LastError = $"JS interop failed: {jsEx.Message}";
            return false;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }

    public Task<bool> Guest()
    {
        // Local-only guest session — no Firebase call needed
        Token = "guest-token";
        Email = "guest@smartx.local";
        LastError = null;
        OnStateChange?.Invoke();       
        return Task.FromResult(true);
    }

    public async Task<bool> RestoreAsync()
    {
        try
        {
            var result = await _js.InvokeAsync<FirebaseResult>("smartxFirebase.currentUser");
            if (result?.Success != true) return false;
            Token = result.Token;
            Email = result.Email;
            OnStateChange?.Invoke();   
            return true;
        }
        catch { return false; }
    }

    public async Task LogoutAsync()
    {
        try { await _js.InvokeVoidAsync("smartxFirebase.signOut"); } catch { }
        Email = null;
        Token = null;
        OnStateChange?.Invoke();       
    }

    private class FirebaseResult
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? Email { get; set; }
        public string? Error { get; set; }
    }
}