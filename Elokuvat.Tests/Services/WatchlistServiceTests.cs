using System.Security.Claims;
using Elokuvat.Api.Data;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using NSubstitute;

namespace Elokuvat.Tests.Services;

public class WatchlistServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly IAuthorizationService _authz = Substitute.For<IAuthorizationService>();
    private readonly WatchlistService _sut;

    public WatchlistServiceTests()
    {
        _sut = new WatchlistService(_db, _authz);

        _db.Titles.AddRange(
            new Title { Id = 1, Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148, CreatedByUserId = 1 },
            new Title { Id = 2, Name = "Dark", Type = TitleType.Series, ReleaseYear = 2017, CreatedByUserId = 1 });
        _db.SaveChanges();
    }

    private void AuthorizationReturns(bool allowed) =>
        _authz.AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), Arg.Any<string>())
              .Returns(allowed ? AuthorizationResult.Success() : AuthorizationResult.Failed());

    [Fact]
    public async Task Add_NewTitle_StartsAsPlanned()
    {
        var result = await _sut.AddAsync(1, 1);

        Assert.Equal(WatchStatus.Planned, result.Status);
        Assert.Equal("Inception", result.TitleName);
    }

    [Fact]
    public async Task Add_UnknownTitle_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.AddAsync(1, 999));

    [Fact]
    public async Task Add_SameTitleTwice_ThrowsConflict()
    {
        await _sut.AddAsync(1, 1);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.AddAsync(1, 1));
    }

    [Fact]
    public async Task Add_SameTitleForDifferentUsers_IsAllowed()
    {
        await _sut.AddAsync(1, 1);
        await _sut.AddAsync(2, 1);

        Assert.Equal(2, _db.WatchlistItems.Count());
    }

    [Fact]
    public async Task GetMine_ReturnsOnlyOwnItems()
    {
        await _sut.AddAsync(1, 1);
        await _sut.AddAsync(2, 2);

        var result = await _sut.GetMineAsync(1);

        var item = Assert.Single(result);
        Assert.Equal(1, item.TitleId);
    }

    [Fact]
    public async Task UpdateStatus_UnknownStatus_ThrowsBusinessRule()
    {
        AuthorizationReturns(true);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.UpdateStatusAsync(1, TestHelpers.MakeUser(1), (WatchStatus)99));
    }

    [Fact]
    public async Task UpdateStatus_NotOwnerOrAdmin_ThrowsForbidden()
    {
        var item = await _sut.AddAsync(1, 1);
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _sut.UpdateStatusAsync(item.Id, TestHelpers.MakeUser(2), WatchStatus.Watched));

        Assert.Equal(WatchStatus.Planned, _db.WatchlistItems.Single().Status);
    }

    [Fact]
    public async Task UpdateStatus_Allowed_ChangesStatus()
    {
        var item = await _sut.AddAsync(1, 1);
        AuthorizationReturns(true);

        var result = await _sut.UpdateStatusAsync(item.Id, TestHelpers.MakeUser(1), WatchStatus.Watched);

        Assert.Equal(WatchStatus.Watched, result.Status);
    }

    [Fact]
    public async Task Delete_NotOwnerOrAdmin_ThrowsForbiddenAndKeepsItem()
    {
        var item = await _sut.AddAsync(1, 1);
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() => _sut.DeleteAsync(item.Id, TestHelpers.MakeUser(2)));

        Assert.Single(_db.WatchlistItems);
    }

    [Fact]
    public async Task Delete_Allowed_RemovesItem()
    {
        var item = await _sut.AddAsync(1, 1);
        AuthorizationReturns(true);

        await _sut.DeleteAsync(item.Id, TestHelpers.MakeUser(1));

        Assert.Empty(_db.WatchlistItems);
    }

    [Fact]
    public async Task Delete_UnknownItem_ThrowsNotFound()
    {
        AuthorizationReturns(true);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteAsync(999, TestHelpers.MakeUser(1)));
    }
}