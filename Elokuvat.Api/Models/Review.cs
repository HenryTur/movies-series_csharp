using Elokuvat.Api.Authorization;

namespace Elokuvat.Api.Models;

public class Review : IOwnedResource
{
    public int Id { get; set; }
    public int Rating { get; set; }            // 1-5
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int TitleId { get; set; }
    public Title Title { get; set; } = null!;

    int IOwnedResource.OwnerId => UserId;
}