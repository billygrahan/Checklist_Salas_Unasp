using Microsoft.EntityFrameworkCore;
using SalasUnasp.Application.Contracts.Common;
using SalasUnasp.Application.Contracts.Persistence;
using SalasUnasp.Application.Contracts.Rooms;
using SalasUnasp.Domain;

namespace SalasUnasp.Application.Services;

public sealed class RoomService(IAppDbContext db) : IRoomService
{
    public async Task<IReadOnlyList<RoomDto>> ListAsync(CancellationToken ct = default) => (await db.Rooms.AsNoTracking().OrderBy(x => x.RoomNumber).ToListAsync(ct)).Select(RoomDto.From).ToList();
    public async Task<RoomDto?> GetAsync(int id, CancellationToken ct = default) { var x = await db.Rooms.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct); return x is null ? null : RoomDto.From(x); }
    public async Task<AppResult<RoomDto>> CreateAsync(RoomRequest request, CancellationToken ct = default)
    {
        var error = await Validate(request, null, ct); if (error is not null) return AppResult<RoomDto>.Fail(error.Value.Status, error.Value.Message);
        var room = Map(new Room(), request); db.Rooms.Add(room); await db.SaveChangesAsync(ct); return AppResult<RoomDto>.Ok(RoomDto.From(room));
    }
    public async Task<AppResult<RoomDto>> UpdateAsync(int id, RoomRequest request, CancellationToken ct = default)
    {
        var room = await db.Rooms.FindAsync([id], ct); if (room is null) return AppResult<RoomDto>.Fail(ResultStatus.NotFound, "Sala não encontrada.");
        var error = await Validate(request, id, ct); if (error is not null) return AppResult<RoomDto>.Fail(error.Value.Status, error.Value.Message);
        Map(room, request); await db.SaveChangesAsync(ct); return AppResult<RoomDto>.Ok(RoomDto.From(room));
    }
    public async Task<AppResult<bool>> DeleteAsync(int id, CancellationToken ct = default)
    {
        var room = await db.Rooms.FindAsync([id], ct); if (room is null) return AppResult<bool>.Fail(ResultStatus.NotFound, "Sala não encontrada.");
        if (await db.Checklists.AnyAsync(x => x.RoomId == id, ct)) return AppResult<bool>.Fail(ResultStatus.Conflict, "A sala possui checklists associados e não pode ser excluída.");
        db.Rooms.Remove(room); await db.SaveChangesAsync(ct); return AppResult<bool>.Ok(true);
    }
    private async Task<(ResultStatus Status,string Message)?> Validate(RoomRequest r, int? id, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(r.RoomNumber) || string.IsNullOrWhiteSpace(r.ClassGroup)) return (ResultStatus.Invalid, "Número da sala e turma são obrigatórios.");
        var number=r.RoomNumber.Trim(); if(await db.Rooms.AnyAsync(x=>x.RoomNumber==number && x.Id!=id,ct)) return (ResultStatus.Conflict,$"A sala {number} já está cadastrada."); return null;
    }
    private static Room Map(Room x, RoomRequest r)
    {
        x.RoomNumber=r.RoomNumber.Trim(); x.Name=x.RoomNumber; x.ClassGroup=r.ClassGroup.Trim(); x.Brand=r.Brand?.Trim()??""; x.SerialNumber=r.SerialNumber?.Trim()??""; x.AssetTag=r.AssetTag?.Trim()??""; x.MacAddress=r.MacAddress?.Trim()??""; x.Cpu=r.Cpu?.Trim()??""; x.Memory=r.Memory?.Trim()??""; x.Gpu=r.Gpu?.Trim()??""; x.Storage=r.Storage?.Trim()??""; x.ComputerName=r.ComputerName?.Trim()??""; x.WindowsLicense=r.WindowsLicense?.Trim()??""; x.Antivirus=r.Antivirus?.Trim()??""; x.Television=r.Television?.Trim()??""; x.Observation=r.Observation?.Trim()??""; x.UpdatedAtUtc=DateTime.UtcNow; return x;
    }
}
