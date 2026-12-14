namespace SalasUnasp.Mobile.Services;

public sealed record AuthSession(string AccessToken, string RefreshToken, DateTimeOffset AccessTokenExpiresAtUtc, UserProfile User);
public sealed record UserProfile(int Id, string Name, string Role, DateTime CreatedAtUtc);

public sealed class SecureSessionStore
{
    private const string Key = "auth_session_v1";
    private static readonly System.Text.Json.JsonSerializerOptions Json = new(System.Text.Json.JsonSerializerDefaults.Web);
    public async Task<AuthSession?> ReadAsync()
    {
        try { var raw = await SecureStorage.Default.GetAsync(Key); return string.IsNullOrWhiteSpace(raw) ? null : System.Text.Json.JsonSerializer.Deserialize<AuthSession>(raw, Json); }
        catch { return null; }
    }
    public Task SaveAsync(AuthSession session) => SecureStorage.Default.SetAsync(Key, System.Text.Json.JsonSerializer.Serialize(session, Json));
    public void Clear() => SecureStorage.Default.Remove(Key);
}
