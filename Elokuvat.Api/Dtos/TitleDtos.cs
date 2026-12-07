using System.ComponentModel.DataAnnotations;
using Elokuvat.Api.Models;

namespace Elokuvat.Api.Dtos;

public class CreateTitleRequest
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public TitleType Type { get; set; }

    [Range(1888, 2100)]
    public int ReleaseYear { get; set; }

    public int? RuntimeMinutes { get; set; }

    public List<int> GenreIds { get; set; } = new();
}

public class CreateEpisodeRequest
{
    [Range(1, 100)] public int SeasonNumber { get; set; }
    [Range(1, 1000)] public int EpisodeNumber { get; set; }
    [Required, StringLength(200)] public string Name { get; set; } = string.Empty;
    [Range(1, 600)] public int RuntimeMinutes { get; set; }
}

public record TitleListItem(int Id, string Name, TitleType Type, int ReleaseYear, int ReviewCount);

public record EpisodeDto(int Id, int SeasonNumber, int EpisodeNumber, string Name, int RuntimeMinutes);
public record CastDto(int ActorId, string ActorName, string CharacterName);

public record TitleDetail(
    int Id, string Name, TitleType Type, int ReleaseYear, int? RuntimeMinutes,
    List<string> Genres, List<EpisodeDto> Episodes, List<CastDto> Cast);