using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SalasUnasp.Mobile.Services;

/// <summary>Transporte REST; renova uma vez e repete chamadas autenticadas após 401.</summary>
public sealed class ApiClient(LocalStore settings, SecureSessionStore sessions)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly HttpClient Http = new();
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public async Task<T?> GetAsync<T>(string path, CancellationToken ct = default) => await SendAsync<T>(HttpMethod.Get, path, null, true, ct);
    public async Task<T?> SendAsync<T>(HttpMethod method, string path, object? body = null, bool authenticated = true, CancellationToken ct = default)
    {
        using var first = await CreateRequestAsync(method, path, body, authenticated, ct);
        var response = await Http.SendAsync(first, ct);
        if (response.StatusCode == HttpStatusCode.Unauthorized && authenticated && await RefreshAsync(ct))
        {
            response.Dispose();
            using var retry = await CreateRequestAsync(method, path, body, true, ct);
            response = await Http.SendAsync(retry, ct);
        }
        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var payload = await response.Content.ReadAsStringAsync(ct);
                throw new ApiException((int)response.StatusCode, ExtractMessage(payload));
            }
            if (response.StatusCode == HttpStatusCode.NoContent || typeof(T) == typeof(object)) return default;
            return await response.Content.ReadFromJsonAsync<T>(Json, ct);
        }
    }

    public async Task<bool> RefreshAsync(CancellationToken ct = default)
    {
        await _refreshLock.WaitAsync(ct);
        try
        {
            var current = await sessions.ReadAsync();
            if (current is null || string.IsNullOrWhiteSpace(current.RefreshToken)) return false;
            try
            {
                var result = await SendAsync<TokenPair>(HttpMethod.Post, "api/auth/refresh", new { refreshToken = current.RefreshToken }, false, ct);
                if (result is null) return false;
                await sessions.SaveAsync(new(result.AccessToken, result.RefreshToken, result.AccessTokenExpiresAtUtc, result.User));
                return true;
            }
            catch { sessions.Clear(); return false; }
        }
        finally { _refreshLock.Release(); }
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(HttpMethod method, string path, object? body, bool auth, CancellationToken ct)
    {
        var config = await settings.SettingsAsync();
        var baseUrl = config.ApiBaseUrl.EndsWith('/') ? config.ApiBaseUrl : config.ApiBaseUrl + "/";
        var request = new HttpRequestMessage(method, new Uri(new Uri(baseUrl), path.TrimStart('/')));
        if (body is not null) request.Content = JsonContent.Create(body, options: Json);
        if (auth)
        {
            var session = await sessions.ReadAsync();
            if (session is null) throw new ApiException(401, "Sua sessão expirou. Entre novamente.");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
        }
        return request;
    }
    private static string ExtractMessage(string json)
    {
        try { using var doc = JsonDocument.Parse(json); return doc.RootElement.TryGetProperty("message", out var msg) ? msg.GetString() ?? "Falha na API." : json; }
        catch { return string.IsNullOrWhiteSpace(json) ? "Não foi possível concluir a solicitação." : json; }
    }
    public sealed record TokenPair(string AccessToken, string RefreshToken, DateTimeOffset AccessTokenExpiresAtUtc, UserProfile User);
}

public sealed class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
