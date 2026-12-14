using System.Security.Cryptography;
using System.Text;
using SalasUnasp.Mobile.Features.Rooms.Domain;

namespace SalasUnasp.Mobile.Services;

/// <summary>Backend falso, local e em memória, usado apenas para apresentar os fluxos do aplicativo.</summary>
public sealed class DemoBackend
{
    private readonly object _gate = new();
    private readonly List<Classroom> _rooms =
    [
        new() { Id = 1, RoomNumber = "1", ClassGroup = "1º ano A", Brand = "Dell", SerialNumber = "GJSHBDZ12", AssetTag = "12892", MacAddress = "A4-1F-72-FB-3F-EE", Cpu = "Intel Core i5-4570 3.20GHz", Memory = "4 GB DDR3", Gpu = "NVIDIA GeForce 210", Storage = "224 GB", ComputerName = "UCB-UEC-EBSL-04", WindowsLicense = "Windows 10 Pro", Antivirus = "Kaspersky", Television = "LG · modelo 43LM6300", Observation = "Sala de demonstração." },
        new() { Id = 2, RoomNumber = "2", ClassGroup = "2º ano B", Brand = "Positivo", ComputerName = "UNASP-SALA-02", Television = "Samsung · modelo não informado", Observation = "Complete os dados na demonstração." }
    ];
    private string _name = "billy";
    private string _password = "Admin@123";

    public UserProfile Authenticate(string name, string password)
    {
        lock (_gate)
        {
            if (!string.Equals(name.Trim(), _name, StringComparison.OrdinalIgnoreCase) || !Matches(password, _password))
                throw new InvalidOperationException("Usuário ou senha incorretos. Use billy / Admin@123 para a demonstração.");
            return CurrentUser();
        }
    }

    public UserProfile Register(string name, string password, string inviteCode)
    {
        lock (_gate)
        {
            if (!string.Equals(inviteCode.Trim(), "UNASP2026", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Código de convite inválido. Na demonstração, use UNASP2026.");
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Informe um nome de usuário.");
            if (password.Length < 8) throw new InvalidOperationException("A senha precisa ter ao menos 8 caracteres.");
            _name = name.Trim(); _password = password;
            return CurrentUser();
        }
    }

    public UserProfile ValidateSession(string name)
    {
        lock (_gate)
            return string.Equals(name, _name, StringComparison.OrdinalIgnoreCase) ? CurrentUser() : throw new InvalidOperationException("A sessão demonstrativa expirou.");
    }

    public UserProfile UpdateProfile(string name, string? currentPassword, string? newPassword)
    {
        lock (_gate)
        {
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (!Matches(currentPassword ?? "", _password)) throw new InvalidOperationException("A senha atual não confere.");
                if (newPassword.Length < 8) throw new InvalidOperationException("A nova senha deve ter ao menos 8 caracteres.");
                _password = newPassword;
            }
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Informe o nome de usuário.");
            _name = name.Trim();
            return CurrentUser();
        }
    }

    public IReadOnlyList<Classroom> ListRooms() { lock (_gate) return _rooms.OrderBy(x => int.TryParse(x.RoomNumber, out var n) ? n : int.MaxValue).Select(Clone).ToArray(); }
    public Classroom? GetRoom(int id) { lock (_gate) { var r = _rooms.FirstOrDefault(x => x.Id == id); return r is null ? null : Clone(r); } }
    public void SaveRoom(Classroom room)
    {
        lock (_gate)
        {
            room.UpdatedAtUtc = DateTime.UtcNow;
            if (room.Id == 0) { room.Id = _rooms.Count == 0 ? 1 : _rooms.Max(x => x.Id) + 1; _rooms.Add(Clone(room)); return; }
            var index = _rooms.FindIndex(x => x.Id == room.Id);
            if (index < 0) throw new KeyNotFoundException("Sala não encontrada nesta demonstração.");
            _rooms[index] = Clone(room);
        }
    }
    public void DeleteRoom(int id) { lock (_gate) _rooms.RemoveAll(x => x.Id == id); }

    private UserProfile CurrentUser() => new(1, _name, "Colaborador", DateTime.UtcNow);
    private static Classroom Clone(Classroom x) => new() { Id=x.Id, RoomNumber=x.RoomNumber, ClassGroup=x.ClassGroup, Brand=x.Brand, SerialNumber=x.SerialNumber, AssetTag=x.AssetTag, MacAddress=x.MacAddress, Cpu=x.Cpu, Memory=x.Memory, Gpu=x.Gpu, Storage=x.Storage, ComputerName=x.ComputerName, WindowsLicense=x.WindowsLicense, Antivirus=x.Antivirus, Television=x.Television, Observation=x.Observation, UpdatedAtUtc=x.UpdatedAtUtc };
    private static bool Matches(string value, string expected) { var a=Encoding.UTF8.GetBytes(value); var b=Encoding.UTF8.GetBytes(expected); return a.Length==b.Length && CryptographicOperations.FixedTimeEquals(a,b); }
}
