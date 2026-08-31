namespace TransportSystemMVP.Models;

public class Vehicle
{
    public int Id { get; set; }
    public string PlateNo { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Capacity { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public int OfficeId { get; set; }
    public Office Office { get; set; } = null!;

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
