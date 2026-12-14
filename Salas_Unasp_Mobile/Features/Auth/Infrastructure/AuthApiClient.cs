using System.Net.Http.Json;
using SalasUnasp.Mobile.Services;

namespace SalasUnasp.Mobile.Features.Auth.Infrastructure;

public sealed class AuthApiClient(ApiClient api, SecureSessionStore store)
{
    public async Task<AuthSession> LoginAsync(string name, string password)
    {
        var result = await api.SendAsync<LoginResponse>(HttpMethod.Post, "api/auth/login", new { name, password }, false)
            ?? throw new InvalidOperationException("A API não retornou uma sessão.");
        var session = new AuthSession(result.AccessToken, result.RefreshToken, result.AccessTokenExpiresAtUtc, result.User);
        await store.SaveAsync(session); return session;
    }
    public async Task<AuthSession> RegisterAsync(string name, string password, string inviteCode)
    {
        var result = await api.SendAsync<LoginResponse>(HttpMethod.Post, "api/auth/register", new { name, password, inviteCode }, false)
            ?? throw new InvalidOperationException("A API não retornou uma sessão.");
        var session = new AuthSession(result.AccessToken, result.RefreshToken, result.AccessTokenExpiresAtUtc, result.User);
        await store.SaveAsync(session); return session;
    }
    public async Task<AuthSession?> RestoreAsync()
    {
        var session = await store.ReadAsync(); if (session is null) return null;
        if (session.AccessTokenExpiresAtUtc <= DateTimeOffset.UtcNow.AddMinutes(1) && !await api.RefreshAsync()) return null;
        try
        {
            var user = await api.GetAsync<UserProfile>("api/auth/me");
            if (user is null) return null;
            var current = await store.ReadAsync() ?? session;
            var updated = current with { User = user }; await store.SaveAsync(updated); return updated;
        }
        catch (ApiException ex) when (ex.StatusCode is 401 or 403) { store.Clear(); return null; }
        catch (ApiException) { return session; }
        catch (HttpRequestException) { return session; }
    }
    public async Task<UserProfile?> UpdateProfileAsync(string name, string? currentPassword, string? newPassword)
    {
        var user = await api.SendAsync<UserProfile>(HttpMethod.Put, "api/auth/me", new { name, currentPassword, newPassword });
        if (user is not null && await store.ReadAsync() is { } session) await store.SaveAsync(session with { User = user });
        return user;
    }
    public async Task SignOutAsync()
    {
        var session = await store.ReadAsync();
        if (session is not null && session.AccessTokenExpiresAtUtc <= DateTimeOffset.UtcNow.AddMinutes(1))
        {
            await api.RefreshAsync();
            session = await store.ReadAsync();
        }
        if (session is not null)
            try { await api.SendAsync<object>(HttpMethod.Post, "api/auth/logout", new { refreshToken = session.RefreshToken }); } catch { }
        store.Clear();
    }
    public void Clear() => store.Clear();
    private sealed record LoginResponse(string AccessToken, string RefreshToken, DateTimeOffset AccessTokenExpiresAtUtc, UserProfile User);
}
