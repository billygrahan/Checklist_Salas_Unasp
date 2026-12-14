using SalasUnasp.Application.Contracts.Common;

namespace SalasUnasp.Application.Contracts.Checklists;

public interface IChecklistService
{
    Task<IReadOnlyList<ChecklistDto>> ListAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ChecklistDto>> ListByDayAsync(DateOnly date, int? roomId, CancellationToken cancellationToken = default);
    Task<AppResult<IReadOnlyList<ChecklistDto>>> ListByMonthAsync(int year, int month, int? roomId, CancellationToken cancellationToken = default);
    Task<ChecklistDto?> GetLatestAsync(int roomId, CancellationToken cancellationToken = default);
    Task<AppResult<ChecklistDto>> CreateAsync(ChecklistRequest request, int userId, string userName, CancellationToken cancellationToken = default);
    Task<AppResult<ChecklistDto>> UpdateAsync(int id, ChecklistRequest request, int userId, bool isManager, CancellationToken cancellationToken = default);
    Task<AppResult<bool>> DeleteAsync(int id, int userId, bool isManager, CancellationToken cancellationToken = default);
}
