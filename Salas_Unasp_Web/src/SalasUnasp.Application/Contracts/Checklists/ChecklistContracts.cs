using SalasUnasp.Domain;

namespace SalasUnasp.Application.Contracts.Checklists;

public sealed record ChecklistRequest(int RoomId, DateTime CheckedAtUtc, bool Computer, bool Monitor, bool Mouse, bool Keyboard, bool SoundOutput, bool Television, bool Internet, bool Cables, string? Comment);

public sealed record ChecklistDto(int Id, int RoomId, string RoomName, DateTime CheckedAtUtc, int? CreatedByUserId, string CreatedByName, bool Computer, bool Monitor, bool Mouse, bool Keyboard, bool SoundOutput, bool Television, bool Internet, bool Cables, string? Comment)
{
    public static ChecklistDto From(DailyChecklist c) => new(c.Id, c.RoomId, c.Room.Name, c.CheckedAtUtc, c.CreatedByUserId, c.CreatedByName, c.Computer, c.Monitor, c.Mouse, c.Keyboard, c.SoundOutput, c.Television, c.Internet, c.Cables, c.Comment);
}
