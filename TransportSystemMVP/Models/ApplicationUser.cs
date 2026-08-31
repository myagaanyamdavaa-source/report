namespace TransportSystemMVP.Models;

public class ApplicationUser
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Operator";
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
