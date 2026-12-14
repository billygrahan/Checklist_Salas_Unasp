using SalasUnasp.Application.Contracts.Common;
using SalasUnasp.Application.Contracts.Users;
using SalasUnasp.Domain;
namespace SalasUnasp.Application.Contracts.Auth;
public interface IAuthService
{
 Task<AppResult<LoginResponse>> LoginAsync(LoginRequest request,CancellationToken ct=default);
 Task<AppResult<LoginResponse>> RegisterAsync(string name,string password,CancellationToken ct=default);
 Task LogoutAsync(string tokenId,DateTime expiresAtUtc,string refreshToken,CancellationToken ct=default);
 Task<AppResult<LoginResponse>> RefreshAsync(string refreshToken,CancellationToken ct=default);
 Task<AppUser?> GetUserAsync(int userId,CancellationToken ct=default);
 Task<AppResult<UserDto>> UpdateProfileAsync(int userId,UpdateProfileRequest request,CancellationToken ct=default);
}
