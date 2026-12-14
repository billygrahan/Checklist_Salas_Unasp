namespace SalasUnasp.Mobile.Features.Rooms.Domain;

/// <summary>Inventário de um ambiente escolar. Mantém os dados opcionais como texto porque os valores variam entre equipamentos.</summary>
public sealed class Classroom
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = "";
    public string ClassGroup { get; set; } = "";
    public string Brand { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public string AssetTag { get; set; } = "";
    public string MacAddress { get; set; } = "";
    public string Cpu { get; set; } = "";
    public string Memory { get; set; } = "";
    public string Gpu { get; set; } = "";
    public string Storage { get; set; } = "";
    public string ComputerName { get; set; } = "";
    public string WindowsLicense { get; set; } = "";
    public string Antivirus { get; set; } = "";
    public string Television { get; set; } = "";
    public string Observation { get; set; } = "";
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
