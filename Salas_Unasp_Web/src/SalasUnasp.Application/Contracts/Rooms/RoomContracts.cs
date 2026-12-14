using SalasUnasp.Domain;

namespace SalasUnasp.Application.Contracts.Rooms;

public sealed record RoomRequest(string RoomNumber, string ClassGroup, string? Brand, string? SerialNumber, string? AssetTag, string? MacAddress, string? Cpu, string? Memory, string? Gpu, string? Storage, string? ComputerName, string? WindowsLicense, string? Antivirus, string? Television, string? Observation);
public sealed record RoomDto(int Id, string RoomNumber, string ClassGroup, string Brand, string SerialNumber, string AssetTag, string MacAddress, string Cpu, string Memory, string Gpu, string Storage, string ComputerName, string WindowsLicense, string Antivirus, string Television, string Observation, DateTime UpdatedAtUtc)
{
    public static RoomDto From(Room x) => new(x.Id, x.RoomNumber, x.ClassGroup, x.Brand, x.SerialNumber, x.AssetTag, x.MacAddress, x.Cpu, x.Memory, x.Gpu, x.Storage, x.ComputerName, x.WindowsLicense, x.Antivirus, x.Television, x.Observation, x.UpdatedAtUtc);
}
