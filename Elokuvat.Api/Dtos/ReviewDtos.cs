using System.ComponentModel.DataAnnotations;

namespace Elokuvat.Api.Dtos;

public class CreateReviewRequest
{
    public int Rating { get; set; }                 // 1-5 tarkistetaan servicessä
    [StringLength(2000)] public string? Comment { get; set; }
}

public record ReviewDto(int Id, int Rating, string? Comment, string Username, DateTime CreatedAt, int UserId);