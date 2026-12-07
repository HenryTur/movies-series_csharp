using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elokuvat.Api.Controllers;

[ApiController]
[Route("api/titles/{titleId:int}/reviews")]
public class ReviewsController(IReviewService reviews) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetForTitle(int titleId)
        => Ok(await reviews.GetForTitleAsync(titleId));

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(int titleId, CreateReviewRequest request)
        => Ok(await reviews.CreateAsync(titleId, User, request));

    // Alkukauttaviiva ohittaa luokan Route-osan
    [Authorize]
    [HttpPut("/api/reviews/{id:int}")]
    public async Task<ActionResult<ReviewDto>> Update(int id, CreateReviewRequest request)
        => Ok(await reviews.UpdateAsync(id, User, request));

    [Authorize]
    [HttpDelete("/api/reviews/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await reviews.DeleteAsync(id, User);
        return NoContent();
    }
}