namespace Elokuvat.Api.Models;

public class Episode
{
    public int Id { get; set; }
    public int SeasonNumber { get; set; }
    public int EpisodeNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RuntimeMinutes { get; set; }

    public int TitleId { get; set; }
    public Title Title { get; set; } = null!;
}