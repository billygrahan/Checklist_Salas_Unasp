using Microsoft.Extensions.Logging;
using SalasUnasp.Mobile.Features.Rooms.Application;
using SalasUnasp.Mobile.Features.Rooms.Infrastructure;
using SalasUnasp.Mobile.Services;
using SalasUnasp.Mobile.Features.Auth.Infrastructure;

namespace SalasUnasp.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton<LocalStore>();
        builder.Services.AddSingleton<SecureSessionStore>();
        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<AuthApiClient>();
        builder.Services.AddSingleton<IClassroomRepository, ApiClassroomRepository>();
        builder.Services.AddSingleton<ClassroomService>();
        builder.Services.AddSingleton<SessionService>();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
