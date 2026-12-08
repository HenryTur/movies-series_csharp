using System.Security.Claims;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using NSubstitute;

namespace Elokuvat.Tests.Services;

public class CastServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly IAuthorizationService _authz = Substitute.For<IAuthorizationService>();
    private readonly ClaimsPrincipal _user = TestHelpers.MakeUser(1);
    private readonly CastService _sut;

    public CastServiceTests()
    {
        _sut = new CastService(_db, _authz);
        AuthorizationReturns(true);

        _db.Titles.Add(new Title { Id = 1, Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148, CreatedByUserId = 1 });
        _db.Actors.Add(new Actor { Id = 1, Name = "Leonardo DiCaprio" });
        _db.SaveChanges();
    }

    private void AuthorizationReturns(bool allowed) =>
        _authz.AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), Arg.Any<string>())
              .Returns(allowed ? AuthorizationResult.Success() : AuthorizationResult.Failed());

    private static AddCastRequest Request(int actorId = 1) =>
        new() { ActorId = actorId, CharacterName = "Cobb" };

    [Fact]
    public async Task Add_ValidRequest_SavesRole()
    {
        var result = await _sut.AddAsync(1, Request(), _user);

        Assert.Equal("Leonardo DiCaprio", result.ActorName);
        Assert.Equal("Cobb", result.CharacterName);
        Assert.Single(_db.Roles);
    }

    [Fact]
    public async Task Add_UnknownTitle_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.AddAsync(999, Request(), _user));

    [Fact]
    public async Task Add_UnknownActor_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.AddAsync(1, Request(999), _user));

    [Fact]
    public async Task Add_NotOwnerOrAdmin_ThrowsForbidden()
    {
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() => _sut.AddAsync(1, Request(), TestHelpers.MakeUser(2)));

        Assert.Empty(_db.Roles);
    }

    [Fact]
    public async Task Add_SameActorTwice_ThrowsConflict()
    {
        await _sut.AddAsync(1, Request(), _user);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.AddAsync(1, Request(), _user));
    }

    [Fact]
    public async Task Remove_Existing_DeletesRole()
    {
        await _sut.AddAsync(1, Request(), _user);

        await _sut.RemoveAsync(1, 1, _user);

        Assert.Empty(_db.Roles);
    }

    [Fact]
    public async Task Remove_UnknownRole_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.RemoveAsync(1, 1, _user));

    [Fact]
    public async Task Remove_NotOwnerOrAdmin_ThrowsForbiddenAndKeepsRole()
    {
        await _sut.AddAsync(1, Request(), _user);
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() => _sut.RemoveAsync(1, 1, TestHelpers.MakeUser(2)));

        Assert.Single(_db.Roles);
    }
}