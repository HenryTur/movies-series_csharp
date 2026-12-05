namespace Elokuvat.Api.Models;

public class Actor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}