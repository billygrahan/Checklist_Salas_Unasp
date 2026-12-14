using SalasUnasp.Mobile.Services;

namespace SalasUnasp.Mobile.Features.Auth.Infrastructure;

/// <summary>Mesmo contrato de autenticação da aplicação, ligado ao backend demonstrativo em memória.</summary>
public sealed class AuthApiClient(DemoBackend backend, SecureSessionStore store)
{
    private const string DemoAccessToken = "demo-access-token";
    private const string DemoRefreshToken = "demo-refresh-token";
    public async Task<AuthSession> LoginAsync(string name, string password) => await CreateSession(backend.Authenticate(name, password));
    public async Task<AuthSession> RegisterAsync(string name, string password, string inviteCode) => await CreateSession(backend.Register(name, password, inviteCode));
    public async Task<AuthSession?> RestoreAsync()
    {
        var session = await store.ReadAsync();
        if (session is null || session.AccessToken != DemoAccessToken) return null;
        if (session.AccessTokenExpiresAtUtc <= DateTimeOffset.UtcNow) { store.Clear(); return null; }
        return session;
    }
    public async Task<UserProfile?> UpdateProfileAsync(string name, string? currentPassword, string? newPassword)
    {
        var profile = backend.UpdateProfile(name, currentPassword, newPassword);
        if (await store.ReadAsync() is { } session) await store.SaveAsync(session with { User = profile });
        return profile;
    }
    public Task SignOutAsync() { store.Clear(); return Task.CompletedTask; }
    public void Clear() => store.Clear();
    private async Task<AuthSession> CreateSession(UserProfile user)
    {
        var session = new AuthSession(DemoAccessToken, DemoRefreshToken, DateTimeOffset.UtcNow.AddDays(30), user);
        await store.SaveAsync(session); return session;
    }
}
