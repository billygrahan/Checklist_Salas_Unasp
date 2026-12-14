using Microsoft.Extensions.DependencyInjection;
using SalasUnasp.Application.Contracts.Auth;
using SalasUnasp.Application.Contracts.Checklists;
using SalasUnasp.Application.Contracts.Rooms;
using SalasUnasp.Application.Services;

namespace SalasUnasp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IChecklistService, ChecklistService>();
        return services;
    }
}
