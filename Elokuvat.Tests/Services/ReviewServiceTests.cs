using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using NSubstitute;
using System.Security.Claims;

namespace Elokuvat.Tests.Services;

public class ReviewServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly IAuthorizationService _authz = Substitute.For<IAuthorizationService>();
    private readonly ReviewService _sut;

    public ReviewServiceTests()
    {
        _sut = new ReviewService(_db, _authz);

        _db.Users.Add(new User { Id = 1, Username = "testi", Email = "t@example.com", PasswordHash = "x" });
        _db.Titles.Add(new Title { Id = 1, Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148, CreatedByUserId = 1 });
        _db.SaveChanges();
    }

    private void AuthorizationReturns(bool allowed) =>
        _authz.AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), Arg.Any<string>())
              .Returns(allowed ? AuthorizationResult.Success() : AuthorizationResult.Failed());

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public async Task Create_RatingOutOfRange_ThrowsBusinessRule(int rating)
    {
        AuthorizationReturns(true);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _sut.CreateAsync(1, TestHelpers.MakeUser(1), new CreateReviewRequest { Rating = rating }));
    }

    [Fact]
    public async Task Create_TitleNotFound_ThrowsNotFound()
    {
        AuthorizationReturns(true);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.CreateAsync(999, TestHelpers.MakeUser(1), new CreateReviewRequest { Rating = 4 }));
    }

    [Fact]
    public async Task Create_NotWatched_ThrowsForbidden()
    {
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _sut.CreateAsync(1, TestHelpers.MakeUser(1), new CreateReviewRequest { Rating = 4 }));

        Assert.Empty(_db.Reviews);
    }

    [Fact]
    public async Task Create_SecondReviewOfSameTitle_ThrowsConflict()
    {
        AuthorizationReturns(true);
        _db.Reviews.Add(new Review { UserId = 1, TitleId = 1, Rating = 3 });
        await _db.SaveChangesAsync();

        await Assert.ThrowsAsync<ConflictException>(() =>
            _sut.CreateAsync(1, TestHelpers.MakeUser(1), new CreateReviewRequest { Rating = 4 }));
    }

    [Fact]
    public async Task Create_ValidRequest_SavesReview()
    {
        AuthorizationReturns(true);

        var result = await _sut.CreateAsync(1, TestHelpers.MakeUser(1),
            new CreateReviewRequest { Rating = 5, Comment = "Hyvä" });

        Assert.Equal(5, result.Rating);
        Assert.Equal("testi", result.Username);
        Assert.Single(_db.Reviews);
    }

    [Fact]
    public async Task Delete_NotOwnerOrAdmin_ThrowsForbiddenAndKeepsReview()
    {
        _db.Reviews.Add(new Review { Id = 10, UserId = 1, TitleId = 1, Rating = 3 });
        await _db.SaveChangesAsync();
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() => _sut.DeleteAsync(10, TestHelpers.MakeUser(2)));

        Assert.Single(_db.Reviews);
    }

    [Fact]
    public async Task Delete_Allowed_RemovesReview()
    {
        _db.Reviews.Add(new Review { Id = 10, UserId = 1, TitleId = 1, Rating = 3 });
        await _db.SaveChangesAsync();
        AuthorizationReturns(true);

        await _sut.DeleteAsync(10, TestHelpers.MakeUser(1));

        Assert.Empty(_db.Reviews);
    }

    [Fact]
    public async Task Delete_UnknownReview_ThrowsNotFound()
    {
        AuthorizationReturns(true);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteAsync(999, TestHelpers.MakeUser(1)));
    }
}