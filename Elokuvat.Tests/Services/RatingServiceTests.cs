using Elokuvat.Api.Data;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using Elokuvat.Api.Services.Rating;

namespace Elokuvat.Tests.Services;

public class RatingServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly RatingService _sut;

    public RatingServiceTests()
    {
        _sut = new RatingService(_db, new SimpleAverageCalculator());

        _db.Users.AddRange(
            new User { Id = 1, Username = "a", Email = "a@example.com", PasswordHash = "x" },
            new User { Id = 2, Username = "b", Email = "b@example.com", PasswordHash = "x" });
        _db.Titles.AddRange(
            new Title { Id = 1, Name = "A", Type = TitleType.Movie, ReleaseYear = 2000, RuntimeMinutes = 90, CreatedByUserId = 1 },
            new Title { Id = 2, Name = "B", Type = TitleType.Movie, ReleaseYear = 2001, RuntimeMinutes = 90, CreatedByUserId = 1 });
        _db.Reviews.AddRange(
            new Review { UserId = 1, TitleId = 1, Rating = 4 },
            new Review { UserId = 2, TitleId = 1, Rating = 2 });
        _db.SaveChanges();
    }

    [Fact]
    public async Task GetAverages_ReturnsAverageForReviewedTitle()
    {
        var result = await _sut.GetAveragesAsync(new[] { 1, 2 });

        Assert.Equal(3.0, result[1]);
    }

    [Fact]
    public async Task GetAverages_TitleWithoutReviews_IsMissing()
    {
        var result = await _sut.GetAveragesAsync(new[] { 1, 2 });

        Assert.False(result.ContainsKey(2));
    }

    [Fact]
    public async Task GetAverages_OnlyRequestedTitles()
    {
        var result = await _sut.GetAveragesAsync(new[] { 2 });

        Assert.Empty(result);
    }
}