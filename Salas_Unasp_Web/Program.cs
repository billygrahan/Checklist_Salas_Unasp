using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SalasUnasp.Application;
using SalasUnasp.Application.Contracts.Persistence;
using SalasUnasp.Domain;
using SalasUnasp.Infrastructure;
using SalasUnasp.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
var jwtSecret = builder.Configuration["Jwt:Secret"];
if (string.IsNullOrWhiteSpace(jwtSecret) || Encoding.UTF8.GetByteCount(jwtSecret) < 32)
    throw new InvalidOperationException("Configure Jwt:Secret com pelo menos 32 bytes via User Secrets ou variável de ambiente.");
if (builder.Environment.IsProduction() && string.IsNullOrWhiteSpace(builder.Configuration["Bootstrap:Password"]))
    throw new InvalidOperationException("Configure Bootstrap:Password antes de publicar a API.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Salas UNASP API", Version = "v1", Description = "API de inventário de salas com autenticação e persistência SQLite." });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization", Type = SecuritySchemeType.Http, Scheme = "bearer",
        BearerFormat = "JWT", In = ParameterLocation.Header,
        Description = "Informe o token JWT retornado pelo login."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new()
    {
        ValidateIssuer = true, ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true, ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30)
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var principal = context.Principal;
            var tokenId = principal?.FindFirstValue(JwtRegisteredClaimNames.Jti);
            var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = principal?.FindFirstValue(ClaimTypes.Role);
            if (string.IsNullOrWhiteSpace(tokenId) || !int.TryParse(userId, out var parsedUserId) || role is null)
            {
                context.Fail("Token inválido.");
                return;
            }

            var db = context.HttpContext.RequestServices.GetRequiredService<IAppDbContext>();
            if (await db.RevokedTokens.AnyAsync(x => x.TokenId == tokenId) ||
                !await db.Users.AsNoTracking().AnyAsync(x => x.Id == parsedUserId))
                context.Fail("Token revogado ou usuário/perfil alterado.");
        }
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();
await DatabaseInitializer.InitializeAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

// A API expõe somente autoatendimento para perfil; não há gerenciamento de outros usuários.
app.MapControllers();

app.Run();
