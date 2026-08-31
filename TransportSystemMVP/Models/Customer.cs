namespace TransportSystemMVP.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public decimal? PricePerKg2026 { get; set; }

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
