using System.Security.Claims;
using Elokuvat.Api.Controllers;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace Elokuvat.Tests.Controllers;

public class ReviewsControllerTests
{
    private readonly IReviewService _service = Substitute.For<IReviewService>();
    private readonly ClaimsPrincipal _user = TestHelpers.MakeUser(7);
    private readonly ReviewsController _controller;

    public ReviewsControllerTests()
    {
        _controller = new ReviewsController(_service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = _user }
            }
        };
    }

    [Fact]
    public async Task Create_PassesTitleAndLoggedInUserToService()
    {
        var request = new CreateReviewRequest { Rating = 5, Comment = "Hyvä" };
        var dto = new ReviewDto(1, 5, "Hyvä", "testi", DateTime.UtcNow, 7);
        _service.CreateAsync(3, _user, request).Returns(dto);

        var result = await _controller.Create(3, request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(dto, ok.Value);
        await _service.Received(1).CreateAsync(3, _user, request);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        var result = await _controller.Delete(10);

        Assert.IsType<NoContentResult>(result);
        await _service.Received(1).DeleteAsync(10, _user);
    }
}