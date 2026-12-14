namespace SalasUnasp.Domain;

public sealed class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.User;
    public DateTime CreatedAtUtc { get; set; }
}
