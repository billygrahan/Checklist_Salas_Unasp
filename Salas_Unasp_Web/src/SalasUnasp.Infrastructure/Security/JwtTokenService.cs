using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using SalasUnasp.Application.Contracts.Security;
using SalasUnasp.Domain;

namespace SalasUnasp.Infrastructure.Security;

public sealed class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public (string Token, DateTime ExpiresAtUtc, string TokenId) Create(AppUser user)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(15);
        var tokenId = Guid.NewGuid().ToString("N");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(configuration["Jwt:Issuer"], configuration["Jwt:Audience"],
            [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Name), new Claim(ClaimTypes.Role, Roles.User), new Claim(JwtRegisteredClaimNames.Jti, tokenId)],
            now, expires, credentials);
        return (new JwtSecurityTokenHandler().WriteToken(token), expires, tokenId);
    }
}
