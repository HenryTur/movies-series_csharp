using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Controllers;

[ApiController]
[Route("api/genres")]
public class GenresController(IGenreService genres) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetAll()
        => Ok(await genres.GetAllAsync());
}