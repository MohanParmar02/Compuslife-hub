namespace CampusLifeHub.Models;

public class Principal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime JoinDate { get; set; }
}