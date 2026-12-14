using SalasUnasp.Domain;

namespace SalasUnasp.Application.Contracts.Users;

public sealed record UserDto(int Id, string Name, string Role, DateTime CreatedAtUtc)
{
    public static UserDto From(AppUser user) => new(user.Id, user.Name, user.Role, user.CreatedAtUtc);
}
