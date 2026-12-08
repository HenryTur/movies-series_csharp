using System.ComponentModel.DataAnnotations;

namespace Elokuvat.Api.Dtos;

public class CreateActorRequest
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
}

public record ActorDto(int Id, string Name);

public class AddCastRequest
{
    public int ActorId { get; set; }

    [Required, StringLength(200)]
    public string CharacterName { get; set; } = string.Empty;
}