namespace Elokuvat.Api.Models;

public class Role
{
    public int TitleId { get; set; }
    public Title Title { get; set; } = null!;

    public int ActorId { get; set; }
    public Actor Actor { get; set; } = null!;

    public string CharacterName { get; set; } = string.Empty;
}