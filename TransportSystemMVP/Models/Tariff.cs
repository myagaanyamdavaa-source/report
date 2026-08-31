namespace TransportSystemMVP.Models;

public class Tariff
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal FuelSurcharge { get; set; }
    public decimal PenaltyRate { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public string Status { get; set; } = "Active";

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
