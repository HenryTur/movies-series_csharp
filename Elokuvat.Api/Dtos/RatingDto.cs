namespace Elokuvat.Api.Dtos;

public record RatingDto(int TitleId, double? Average, int ReviewCount);