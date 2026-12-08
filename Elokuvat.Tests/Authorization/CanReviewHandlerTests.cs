using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Elokuvat.Api.Data;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace Elokuvat.Tests.Authorization;

public class CanReviewHandlerTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();

    private async Task<bool> RunAsync(ClaimsPrincipal user, int titleId)
    {
        var requirement = new CanReviewRequirement();
        var context = new AuthorizationHandlerContext(new[] { requirement }, user, titleId);
        await new CanReviewHandler(_db).HandleAsync(context);
        return context.HasSucceeded;
    }

    private void AddItem(int userId, int titleId, WatchStatus status)
    {
        _db.WatchlistItems.Add(new WatchlistItem { UserId = userId, TitleId = titleId, Status = status });
        _db.SaveChanges();
    }

    [Fact]
    public async Task Watched_Succeeds()
    {
        AddItem(1, 10, WatchStatus.Watched);
        Assert.True(await RunAsync(TestHelpers.MakeUser(1), 10));
    }

    [Theory]
    [InlineData(WatchStatus.Planned)]
    [InlineData(WatchStatus.Watching)]
    public async Task NotYetWatched_Fails(WatchStatus status)
    {
        AddItem(1, 10, status);
        Assert.False(await RunAsync(TestHelpers.MakeUser(1), 10));
    }

    [Fact]
    public async Task NoWatchlistItem_Fails()
        => Assert.False(await RunAsync(TestHelpers.MakeUser(1), 10));

    [Fact]
    public async Task OtherUsersWatchedItem_Fails()
    {
        AddItem(2, 10, WatchStatus.Watched);
        Assert.False(await RunAsync(TestHelpers.MakeUser(1), 10));
    }

    [Fact]
    public async Task WatchedDifferentTitle_Fails()
    {
        AddItem(1, 11, WatchStatus.Watched);
        Assert.False(await RunAsync(TestHelpers.MakeUser(1), 10));
    }

    [Fact]
    public async Task UserWithoutIdClaim_Fails()
    {
        AddItem(1, 10, WatchStatus.Watched);
        Assert.False(await RunAsync(new ClaimsPrincipal(new ClaimsIdentity()), 10));
    }
}