using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Controllers;

[ApiController]
[Route("api/titles")]
public class TitlesController(ITitleService titles, IEpisodeService episodes, ICastService cast) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<TitleListItem>>> GetAll([FromQuery] TitleQuery query)
        => Ok(await titles.GetAllAsync(query));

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
        => Ok(await episodes.AddAsync(id, request, User));

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await titles.DeleteAsync(id, User);
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:int}/cast")]
    public async Task<ActionResult<CastDto>> AddCast(int id, AddCastRequest request)
        => Ok(await cast.AddAsync(id, request, User));

    [Authorize]
    [HttpDelete("{id:int}/cast/{actorId:int}")]
    public async Task<IActionResult> RemoveCast(int id, int actorId)
    {
        await cast.RemoveAsync(id, actorId, User);
        return NoContent();
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TitleDetail>> Update(int id, CreateTitleRequest request)
        => Ok(await titles.UpdateAsync(id, request, User));
}