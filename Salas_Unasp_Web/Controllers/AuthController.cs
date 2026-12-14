using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalasUnasp.Application.Contracts.Auth;
using SalasUnasp.Application.Contracts.Users;

namespace SalasUnasp.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Tags("Autenticação")]
public sealed class AuthController(IAuthService authService, IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    [EndpointSummary("Autentica e retorna tokens de acesso e renovação.")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct) =>
        (await authService.LoginAsync(request, ct)).ToActionResult();

    [HttpPost("register")]
    [EndpointSummary("Cria uma conta de usuário comum usando o código de convite configurado no servidor.")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var expected = configuration["Registration:InviteCode"];
        if (string.IsNullOrWhiteSpace(expected) ||
            string.IsNullOrWhiteSpace(request.InviteCode) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(request.InviteCode)))
        {
            return Forbid();
        }

        return (await authService.RegisterAsync(request.Name, request.Password, ct)).ToActionResult();
    }

    [HttpPost("refresh")]
    [EndpointSummary("Rotaciona o refresh token e renova a sessão.")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request, CancellationToken ct) =>
        (await authService.RefreshAsync(request.RefreshToken, ct)).ToActionResult();

    [Authorize]
    [HttpPost("logout")]
    [EndpointSummary("Revoga a sessão atual.")]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request, CancellationToken ct)
    {
        var jti = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
        var exp = User.FindFirstValue(JwtRegisteredClaimNames.Exp);
        if (jti is null || exp is null)
            return Unauthorized();

        await authService.LogoutAsync(
            jti,
            DateTimeOffset.FromUnixTimeSeconds(long.Parse(exp)).UtcDateTime,
            request.RefreshToken,
            ct);

        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [EndpointSummary("Consulta o perfil autenticado.")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var user = await authService.GetUserAsync(User.GetUserId(), ct);
        return user is null ? NotFound() : Ok(UserDto.From(user));
    }

    [Authorize]
    [HttpPut("me")]
    [EndpointSummary("Atualiza nome e senha do próprio usuário.")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken ct) =>
        (await authService.UpdateProfileAsync(User.GetUserId(), request, ct)).ToActionResult();
}
