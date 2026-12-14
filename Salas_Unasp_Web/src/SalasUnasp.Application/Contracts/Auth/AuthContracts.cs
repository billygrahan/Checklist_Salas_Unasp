using SalasUnasp.Application.Contracts.Users;
namespace SalasUnasp.Application.Contracts.Auth;
public sealed record LoginRequest(string Name, string Password);
public sealed record LoginResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc, UserDto User);
public sealed record RefreshRequest(string RefreshToken);
public sealed record RegisterRequest(string Name, string Password, string InviteCode);
public sealed record UpdateProfileRequest(string Name, string? CurrentPassword, string? NewPassword);
