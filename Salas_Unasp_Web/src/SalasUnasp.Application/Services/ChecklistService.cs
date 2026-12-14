using Microsoft.EntityFrameworkCore;
using SalasUnasp.Application.Contracts.Checklists;
using SalasUnasp.Application.Contracts.Common;
using SalasUnasp.Application.Contracts.Persistence;
using SalasUnasp.Domain;

namespace SalasUnasp.Application.Services;

public sealed class ChecklistService(IAppDbContext db) : IChecklistService
{
    private IQueryable<DailyChecklist> Query() => db.Checklists.AsNoTracking().Include(x => x.Room);

    public async Task<IReadOnlyList<ChecklistDto>> ListAllAsync(CancellationToken cancellationToken = default) =>
        await Query().OrderByDescending(x => x.CheckedAtUtc).Select(x => ChecklistDto.From(x)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ChecklistDto>> ListByDayAsync(DateOnly date, int? roomId, CancellationToken cancellationToken = default)
    {
        var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var query = Query().Where(x => x.CheckedAtUtc >= start && x.CheckedAtUtc < start.AddDays(1));
        if (roomId.HasValue) query = query.Where(x => x.RoomId == roomId.Value);
        return await query.OrderBy(x => x.Room.Name).Select(x => ChecklistDto.From(x)).ToListAsync(cancellationToken);
    }

    public async Task<AppResult<IReadOnlyList<ChecklistDto>>> ListByMonthAsync(int year, int month, int? roomId, CancellationToken cancellationToken = default)
    {
        if (year is < 2000 or > 9999 || month is < 1 or > 12) return AppResult<IReadOnlyList<ChecklistDto>>.Fail(ResultStatus.Invalid, "Informe ano e mês válidos.");
        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var query = Query().Where(x => x.CheckedAtUtc >= start && x.CheckedAtUtc < start.AddMonths(1));
        if (roomId.HasValue) query = query.Where(x => x.RoomId == roomId.Value);
        var rows = await query.OrderBy(x => x.CheckedAtUtc).ThenBy(x => x.Room.Name).Select(x => ChecklistDto.From(x)).ToListAsync(cancellationToken);
        return AppResult<IReadOnlyList<ChecklistDto>>.Ok(rows);
    }

    public async Task<ChecklistDto?> GetLatestAsync(int roomId, CancellationToken cancellationToken = default) =>
        await Query().Where(x => x.RoomId == roomId).OrderByDescending(x => x.CheckedAtUtc).Select(x => ChecklistDto.From(x)).FirstOrDefaultAsync(cancellationToken);

    public async Task<AppResult<ChecklistDto>> CreateAsync(ChecklistRequest request, int userId, string userName, CancellationToken cancellationToken = default)
    {
        if (!await db.Rooms.AnyAsync(x => x.Id == request.RoomId, cancellationToken)) return AppResult<ChecklistDto>.Fail(ResultStatus.NotFound, "Sala não encontrada.");
        var date = DateTime.SpecifyKind(request.CheckedAtUtc, DateTimeKind.Utc).Date;
        if (await db.Checklists.AnyAsync(x => x.RoomId == request.RoomId && x.CheckedAtUtc >= date && x.CheckedAtUtc < date.AddDays(1), cancellationToken)) return AppResult<ChecklistDto>.Fail(ResultStatus.Conflict, "Já existe checklist para essa sala nessa data.");
        var entity = new DailyChecklist { RoomId = request.RoomId, CreatedByUserId = userId, CreatedByName = userName };
        Apply(entity, request);
        db.Checklists.Add(entity); await db.SaveChangesAsync(cancellationToken);
        entity.Room = await db.Rooms.FindAsync([entity.RoomId], cancellationToken) ?? new Room { Id = entity.RoomId };
        return AppResult<ChecklistDto>.Ok(ChecklistDto.From(entity));
    }

    public async Task<AppResult<ChecklistDto>> UpdateAsync(int id, ChecklistRequest request, int userId, bool isManager, CancellationToken cancellationToken = default)
    {
        var entity = await db.Checklists.Include(x => x.Room).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return AppResult<ChecklistDto>.Fail(ResultStatus.NotFound, "Checklist não encontrado.");
        if (!isManager && entity.CreatedByUserId != userId) return AppResult<ChecklistDto>.Fail(ResultStatus.Forbidden, "Você só pode alterar seus próprios checklists.");
        if (!await db.Rooms.AnyAsync(x => x.Id == request.RoomId, cancellationToken)) return AppResult<ChecklistDto>.Fail(ResultStatus.NotFound, "Sala não encontrada.");
        var date = DateTime.SpecifyKind(request.CheckedAtUtc, DateTimeKind.Utc).Date;
        if (await db.Checklists.AnyAsync(x => x.Id != id && x.RoomId == request.RoomId && x.CheckedAtUtc >= date && x.CheckedAtUtc < date.AddDays(1), cancellationToken)) return AppResult<ChecklistDto>.Fail(ResultStatus.Conflict, "Já existe checklist para essa sala nessa data.");
        Apply(entity, request);
        entity.Room = await db.Rooms.FindAsync([entity.RoomId], cancellationToken) ?? entity.Room;
        await db.SaveChangesAsync(cancellationToken);
        return AppResult<ChecklistDto>.Ok(ChecklistDto.From(entity));
    }

    public async Task<AppResult<bool>> DeleteAsync(int id, int userId, bool isManager, CancellationToken cancellationToken = default)
    {
        var entity = await db.Checklists.FindAsync([id], cancellationToken);
        if (entity is null) return AppResult<bool>.Fail(ResultStatus.NotFound, "Checklist não encontrado.");
        if (!isManager && entity.CreatedByUserId != userId) return AppResult<bool>.Fail(ResultStatus.Forbidden, "Você só pode remover seus próprios checklists.");
        db.Checklists.Remove(entity); await db.SaveChangesAsync(cancellationToken);
        return AppResult<bool>.Ok(true);
    }

    private static void Apply(DailyChecklist entity, ChecklistRequest request)
    {
        entity.RoomId = request.RoomId;
        entity.CheckedAtUtc = DateTime.SpecifyKind(request.CheckedAtUtc, DateTimeKind.Utc);
        entity.Computer = request.Computer; entity.Monitor = request.Monitor; entity.Mouse = request.Mouse; entity.Keyboard = request.Keyboard;
        entity.SoundOutput = request.SoundOutput; entity.Television = request.Television; entity.Internet = request.Internet; entity.Cables = request.Cables;
        entity.Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim();
    }
}
