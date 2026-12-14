using SalasUnasp.Mobile.Features.Rooms.Application;
using SalasUnasp.Mobile.Features.Rooms.Domain;
using SalasUnasp.Mobile.Services;

namespace SalasUnasp.Mobile.Features.Rooms.Infrastructure;

public sealed class DemoClassroomRepository(DemoBackend backend) : IClassroomRepository
{
    public Task<IReadOnlyList<Classroom>> ListAsync(CancellationToken cancellationToken = default) => Task.FromResult(backend.ListRooms());
    public Task<Classroom?> GetAsync(string id, CancellationToken cancellationToken = default) => Task.FromResult(int.TryParse(id, out var roomId) ? backend.GetRoom(roomId) : null);
    public Task SaveAsync(Classroom classroom, CancellationToken cancellationToken = default) { backend.SaveRoom(classroom); return Task.CompletedTask; }
    public Task ArchiveAsync(string id, CancellationToken cancellationToken = default) { if (int.TryParse(id, out var roomId)) backend.DeleteRoom(roomId); return Task.CompletedTask; }
}
