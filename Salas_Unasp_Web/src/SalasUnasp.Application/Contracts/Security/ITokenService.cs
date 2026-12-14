using SalasUnasp.Domain;

namespace SalasUnasp.Application.Contracts.Security;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc, string TokenId) Create(AppUser user);
}
