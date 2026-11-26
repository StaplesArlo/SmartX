namespace SmartX.Client.Services;

public class AuthHeaderHandler(AuthState auth) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(auth.Token))
            request.Headers.Authorization = new("Bearer", auth.Token);
        return base.SendAsync(request, ct);
    }
}