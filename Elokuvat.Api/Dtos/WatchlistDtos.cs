using Elokuvat.Api.Models;

namespace Elokuvat.Api.Dtos;

public class AddWatchlistRequest
{
    public int TitleId { get; set; }
}

public class UpdateWatchStatusRequest
{
    public WatchStatus Status { get; set; }
}

public record WatchlistItemDto(int Id, int TitleId, string TitleName, WatchStatus Status, TitleType Type, int ReleaseYear);