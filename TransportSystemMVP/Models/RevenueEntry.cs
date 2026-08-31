namespace TransportSystemMVP.Models;

public class RevenueEntry
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime EntryDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? ContractId { get; set; }
    public Contract? Contract { get; set; }
}
