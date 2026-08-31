namespace TransportSystemMVP.Models;

public class Route
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string OriginPoint { get; set; } = string.Empty;
    public string DestinationPoint { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RegionId { get; set; }
    public Region Region { get; set; } = null!;

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
