using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalasUnasp.Application;
using SalasUnasp.Application.Contracts.Security;
using SalasUnasp.Application.Contracts.Persistence;
using SalasUnasp.Domain;
using SalasUnasp.Infrastructure.Persistence;
using SalasUnasp.Infrastructure.Security;

namespace SalasUnasp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(configuration.GetConnectionString("Default")));
        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        return services;
    }
}
