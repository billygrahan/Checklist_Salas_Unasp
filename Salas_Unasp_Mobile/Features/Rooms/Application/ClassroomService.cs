using SalasUnasp.Mobile.Features.Rooms.Domain;

namespace SalasUnasp.Mobile.Features.Rooms.Application;

/// <summary>Regras de cadastro para salas. Outras entidades (ex.: laboratório) podem ter seus próprios serviços.</summary>
public sealed class ClassroomService(IClassroomRepository repository)
{
    public Task<IReadOnlyList<Classroom>> ListAsync(CancellationToken ct = default) => repository.ListAsync(ct);
    public Task<Classroom?> GetAsync(string id, CancellationToken ct = default) => repository.GetAsync(id, ct);

    public async Task SaveAsync(Classroom classroom, CancellationToken ct = default)
    {
        classroom.RoomNumber = classroom.RoomNumber.Trim();
        classroom.ClassGroup = classroom.ClassGroup.Trim();
        if (string.IsNullOrWhiteSpace(classroom.RoomNumber)) throw new ArgumentException("Informe o número da sala.");
        if (string.IsNullOrWhiteSpace(classroom.ClassGroup)) throw new ArgumentException("Informe a turma atendida.");

        var duplicate = (await repository.ListAsync(ct)).Any(x => x.Id != classroom.Id &&
            string.Equals(x.RoomNumber, classroom.RoomNumber, StringComparison.OrdinalIgnoreCase));
        if (duplicate) throw new ArgumentException($"A sala {classroom.RoomNumber} já está cadastrada.");

        classroom.UpdatedAtUtc = DateTime.UtcNow;
        await repository.SaveAsync(classroom, ct);
    }

    public Task ArchiveAsync(string id, CancellationToken ct = default) => repository.ArchiveAsync(id, ct);
}
