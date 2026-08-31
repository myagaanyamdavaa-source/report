namespace TransportSystemMVP.Models;

public class Driver
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string DriverLicenseNo { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int OfficeId { get; set; }
    public Office Office { get; set; } = null!;

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
