namespace SalasUnasp.Application.Contracts.Users;

public sealed record CreateUserRequest(string Name, string Password, string Role);
public sealed record UpdateUserRequest(string Name, string Role, string? NewPassword);
