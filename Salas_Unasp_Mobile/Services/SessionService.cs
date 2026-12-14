using SalasUnasp.Mobile.Features.Auth.Infrastructure;

namespace SalasUnasp.Mobile.Services;

public sealed class SessionService(AuthApiClient auth)
{
    public string UserName { get; private set; } = "";
    public bool IsLoggedIn { get; private set; }
    public event Action? Changed;
    public async Task RestoreAsync() { var s = await auth.RestoreAsync(); IsLoggedIn = s is not null; UserName = s?.User.Name ?? ""; Changed?.Invoke(); }
    public async Task SignInAsync(string name, string password) { var s = await auth.LoginAsync(name, password); IsLoggedIn = true; UserName = s.User.Name; Changed?.Invoke(); }
    public async Task SignOutAsync() { await auth.SignOutAsync(); IsLoggedIn = false; UserName = ""; Changed?.Invoke(); }
}
