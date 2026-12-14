using SalasUnasp.Mobile.Features.Rooms.Domain;

namespace SalasUnasp.Mobile.Features.Rooms.Application;

public interface IClassroomRepository
{
    Task<IReadOnlyList<Classroom>> ListAsync(CancellationToken cancellationToken = default);
    Task<Classroom?> GetAsync(string id, CancellationToken cancellationToken = default);
    Task SaveAsync(Classroom classroom, CancellationToken cancellationToken = default);
    Task ArchiveAsync(string id, CancellationToken cancellationToken = default);
}
