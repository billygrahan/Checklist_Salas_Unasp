namespace SalasUnasp.Domain;

public sealed class RevokedToken
{
    public int Id { get; set; }
    public string TokenId { get; set; } = "";
    public DateTime ExpiresAtUtc { get; set; }
}
