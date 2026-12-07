using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Controllers;

[ApiController]
[Route("api/titles")]
public class TitlesController(ITitleService titles, IEpisodeService episodes) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TitleListItem>>> GetAll()
        => Ok(await titles.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TitleDetail>> GetById(int id)
        => Ok(await titles.GetByIdAsync(id));

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<TitleDetail>> Create(CreateTitleRequest request)
    {
        var created = await titles.CreateAsync(request, User.GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize]
    [HttpPost("{id:int}/episodes")]
    public async Task<ActionResult<EpisodeDto>> AddEpisode(int id, CreateEpisodeRequest request)
        => Ok(await episodes.AddAsync(id, request));

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await titles.DeleteAsync(id, User);
        return NoContent();
    }
}