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
        => Ok(await reviews.CreateAsync(titleId, User.GetUserId(), request));
}