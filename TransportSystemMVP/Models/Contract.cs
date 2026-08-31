namespace TransportSystemMVP.Models;

public class Contract
{
    public int Id { get; set; }
    public string ContractNo { get; set; } = string.Empty;

    public int RegionId { get; set; }
    public Region Region { get; set; } = null!;

    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public int DriverId { get; set; }
    public Driver Driver { get; set; } = null!;

    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public int TariffId { get; set; }
    public Tariff Tariff { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string OriginPoint { get; set; } = string.Empty;
    public string DestinationPoint { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public string Notes { get; set; } = string.Empty;

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
