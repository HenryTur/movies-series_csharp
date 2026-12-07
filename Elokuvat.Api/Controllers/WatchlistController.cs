using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/watchlist")]
public class WatchlistController(IWatchlistService watchlist) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WatchlistItemDto>>> GetMine()
        => Ok(await watchlist.GetMineAsync(User.GetUserId()));

    [HttpPost]
    public async Task<ActionResult<WatchlistItemDto>> Add(AddWatchlistRequest request)
        => Ok(await watchlist.AddAsync(User.GetUserId(), request.TitleId));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WatchlistItemDto>> UpdateStatus(int id, UpdateWatchStatusRequest request)
        => Ok(await watchlist.UpdateStatusAsync(id, User, request.Status));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await watchlist.DeleteAsync(id, User);
        return NoContent();
    }
}