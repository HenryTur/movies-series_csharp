using Elokuvat.Api.Controllers;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace Elokuvat.Tests.Controllers;

public class RatingControllerTests
{
    private static readonly (int TitleId, double? Average, int ReviewCount)[] Cases =
    {
        (1, 4.5, 2),
        (2, null, 0),
        (3, 3.0, 10)
    };

    public static IEnumerable<object[]> RatingCases()
    {
        foreach (var c in Cases)
            yield return new object[] { c.TitleId, c.Average!, c.ReviewCount };
    }

    [Theory]
    [MemberData(nameof(RatingCases))]
    public async Task Get_ReturnsOkWithRatingFromService(int titleId, double? average, int reviewCount)
    {
        var service = Substitute.For<IRatingService>();
        service.GetForTitleAsync(titleId).Returns(new RatingDto(titleId, average, reviewCount));
        var controller = new RatingController(service);

        var result = await controller.Get(titleId);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<RatingDto>(ok.Value);
        Assert.Equal(titleId, dto.TitleId);
        Assert.Equal(average, dto.Average);
        Assert.Equal(reviewCount, dto.ReviewCount);
        await service.Received(1).GetForTitleAsync(titleId);
    }
}