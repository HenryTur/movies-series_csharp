namespace Elokuvat.Api.Models;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Title> Titles { get; set; } = new List<Title>();
}