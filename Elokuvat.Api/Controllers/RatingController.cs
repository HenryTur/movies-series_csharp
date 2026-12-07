using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Controllers;

[ApiController]
[Route("api/titles/{titleId:int}/rating")]
public class RatingController(IRatingService ratings) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RatingDto>> Get(int titleId)
        => Ok(await ratings.GetForTitleAsync(titleId));
}