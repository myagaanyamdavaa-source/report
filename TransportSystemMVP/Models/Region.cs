namespace TransportSystemMVP.Models;

public class Region
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;

    public ICollection<Route> Routes { get; set; } = new List<Route>();
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}
