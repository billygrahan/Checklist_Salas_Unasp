namespace SalasUnasp.Domain;

public sealed class DailyChecklist
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public int? CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = "";
    public AppUser? CreatedBy { get; set; }
    public DateTime CheckedAtUtc { get; set; }
    public bool Computer { get; set; }
    public bool Monitor { get; set; }
    public bool Mouse { get; set; }
    public bool Keyboard { get; set; }
    public bool SoundOutput { get; set; }
    public bool Television { get; set; }
    public bool Internet { get; set; }
    public bool Cables { get; set; }
    public string? Comment { get; set; }
}
