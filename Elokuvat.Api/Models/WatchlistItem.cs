using Elokuvat.Api.Authorization;

namespace Elokuvat.Api.Models;

public enum WatchStatus { Planned = 0, Watching = 1, Watched = 2 }

public class WatchlistItem : IOwnedResource
{
    public int Id { get; set; }
    public WatchStatus Status { get; set; } = WatchStatus.Planned;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int TitleId { get; set; }
    public Title Title { get; set; } = null!;

    int IOwnedResource.OwnerId => UserId;
}