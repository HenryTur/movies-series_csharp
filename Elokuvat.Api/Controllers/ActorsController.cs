using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Controllers;

[ApiController]
[Route("api/actors")]
public class ActorsController(IActorService actors) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ActorDto>>> GetAll()
        => Ok(await actors.GetAllAsync());

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ActorDto>> Create(CreateActorRequest request)
        => Ok(await actors.CreateAsync(request));
}