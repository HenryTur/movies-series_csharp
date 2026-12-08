using System.Security.Claims;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using NSubstitute;

namespace Elokuvat.Tests.Services;

public class EpisodeServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly IAuthorizationService _authz = Substitute.For<IAuthorizationService>();
    private readonly ClaimsPrincipal _user = TestHelpers.MakeUser(1);
    private readonly EpisodeService _sut;

    public EpisodeServiceTests()
    {
        _sut = new EpisodeService(_db, _authz);
        AuthorizationReturns(true);

        _db.Titles.AddRange(
            new Title { Id = 1, Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148, CreatedByUserId = 1 },
            new Title { Id = 2, Name = "Dark", Type = TitleType.Series, ReleaseYear = 2017, CreatedByUserId = 1 });
        _db.SaveChanges();
    }

    private void AuthorizationReturns(bool allowed) =>
        _authz.AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), Arg.Any<string>())
              .Returns(allowed ? AuthorizationResult.Success() : AuthorizationResult.Failed());

    private static CreateEpisodeRequest Request(int season = 1, int episode = 1) =>
        new() { SeasonNumber = season, EpisodeNumber = episode, Name = "Jakso", RuntimeMinutes = 50 };

    [Fact]
    public async Task Add_ToMovie_ThrowsBusinessRule()
        => await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.AddAsync(1, Request(), _user));

    [Fact]
    public async Task Add_UnknownTitle_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.AddAsync(999, Request(), _user));

    [Fact]
    public async Task Add_NotOwnerOrAdmin_ThrowsForbiddenAndSavesNothing()
    {
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() => _sut.AddAsync(2, Request(), TestHelpers.MakeUser(2)));

        Assert.Empty(_db.Episodes);
    }

    [Fact]
    public async Task Add_DuplicateEpisodeNumber_ThrowsConflict()
    {
        await _sut.AddAsync(2, Request(1, 1), _user);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.AddAsync(2, Request(1, 1), _user));
    }

    [Fact]
    public async Task Add_SameEpisodeNumberInDifferentSeason_IsAllowed()
    {
        await _sut.AddAsync(2, Request(1, 1), _user);

        var result = await _sut.AddAsync(2, Request(2, 1), _user);

        Assert.Equal(2, result.SeasonNumber);
        Assert.Equal(2, _db.Episodes.Count());
    }
}