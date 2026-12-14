using SalasUnasp.Mobile.Features.Rooms.Application;
using SalasUnasp.Mobile.Features.Rooms.Domain;
using SalasUnasp.Mobile.Services;

namespace SalasUnasp.Mobile.Features.Rooms.Infrastructure;

public sealed class ApiClassroomRepository(ApiClient api) : IClassroomRepository
{
    public async Task<IReadOnlyList<Classroom>> ListAsync(CancellationToken ct = default) =>
        await api.GetAsync<List<Classroom>>("api/salas", ct) ?? [];
    public Task<Classroom?> GetAsync(string id, CancellationToken ct = default) => api.GetAsync<Classroom>($"api/salas/{id}", ct);
    public async Task SaveAsync(Classroom room, CancellationToken ct = default)
    {
        if (room.Id == 0)
        {
            var created = await api.SendAsync<Classroom>(HttpMethod.Post, "api/salas", room, true, ct);
            if (created is not null) room.Id = created.Id;
        }
        else await api.SendAsync<Classroom>(HttpMethod.Put, $"api/salas/{room.Id}", room, true, ct);
    }
    public async Task ArchiveAsync(string id, CancellationToken ct = default) =>
        await api.SendAsync<object>(HttpMethod.Delete, $"api/salas/{id}", null, true, ct);
}
