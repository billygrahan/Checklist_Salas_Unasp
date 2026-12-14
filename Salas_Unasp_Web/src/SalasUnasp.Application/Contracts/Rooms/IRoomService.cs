using SalasUnasp.Application.Contracts.Common;
using SalasUnasp.Domain;

namespace SalasUnasp.Application.Contracts.Rooms;

public interface IRoomService
{
    Task<IReadOnlyList<RoomDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<RoomDto?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<AppResult<RoomDto>> CreateAsync(RoomRequest request, CancellationToken cancellationToken = default);
    Task<AppResult<RoomDto>> UpdateAsync(int id, RoomRequest request, CancellationToken cancellationToken = default);
    Task<AppResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
