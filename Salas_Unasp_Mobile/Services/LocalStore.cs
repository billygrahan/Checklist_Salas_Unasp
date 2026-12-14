using SalasUnasp.Mobile.Models;

namespace SalasUnasp.Mobile.Services;

/// <summary>Preferências não sensíveis do dispositivo. Tokens ficam exclusivamente no SecureStorage.</summary>
public sealed class LocalStore
{
    private const string ApiUrlKey = "api_base_url";
    public Task<AppSettings> SettingsAsync() => Task.FromResult(new AppSettings
    {
        ApiBaseUrl = Preferences.Get(ApiUrlKey, "http://10.132.117.93:5000/")
    });

    public Task SaveSettingsAsync(AppSettings settings)
    {
        if (!Uri.TryCreate(settings.ApiBaseUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
            throw new ArgumentException("Informe uma URL HTTP ou HTTPS válida para a API.");
        Preferences.Set(ApiUrlKey, uri.ToString().TrimEnd('/') + "/");
        return Task.CompletedTask;
    }
}
