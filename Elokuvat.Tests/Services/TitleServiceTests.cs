using System.Security.Claims;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using Microsoft.AspNetCore.Authorization;
using NSubstitute;

namespace Elokuvat.Tests.Services;

public class TitleServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly IAuthorizationService _authz = Substitute.For<IAuthorizationService>();
    private readonly IRatingService _ratings = Substitute.For<IRatingService>();
    private readonly ClaimsPrincipal _user = TestHelpers.MakeUser(1);
    private readonly TitleService _sut;

    public TitleServiceTests()
    {
        _sut = new TitleService(_db, _authz, _ratings);

        AuthorizationReturns(true);
        _ratings.GetAveragesAsync(Arg.Any<IReadOnlyCollection<int>>())
                .Returns(new Dictionary<int, double?>());

        _db.Users.Add(new User { Id = 1, Username = "testi", Email = "t@example.com", PasswordHash = "x" });
        _db.Genres.AddRange(
            new Genre { Id = 3, Name = "Toiminta" },
            new Genre { Id = 4, Name = "Scifi" });
        _db.SaveChanges();
    }

    private void AuthorizationReturns(bool allowed) =>
        _authz.AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), Arg.Any<string>())
              .Returns(allowed ? AuthorizationResult.Success() : AuthorizationResult.Failed());

    private static CreateTitleRequest MovieRequest(string name = "Inception", int year = 2010, params int[] genreIds) => new()
    {
        Name = name, Type = TitleType.Movie, ReleaseYear = year, RuntimeMinutes = 148,
        GenreIds = genreIds.ToList()
    };

    private void SeedCatalog()
    {
        var action = _db.Genres.Find(3)!;
        var scifi = _db.Genres.Find(4)!;
        _db.Titles.AddRange(
            new Title { Id = 1, Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148, CreatedByUserId = 1, Genres = new List<Genre> { scifi } },
            new Title { Id = 2, Name = "Dark", Type = TitleType.Series, ReleaseYear = 2017, CreatedByUserId = 1, Genres = new List<Genre> { scifi } },
            new Title { Id = 3, Name = "Matrix", Type = TitleType.Movie, ReleaseYear = 1999, RuntimeMinutes = 136, CreatedByUserId = 1, Genres = new List<Genre> { action, scifi } });
        _db.SaveChanges();
    }

    // ---------- Create ----------

    [Fact]
    public async Task Create_MovieWithoutRuntime_ThrowsBusinessRule()
    {
        var request = new CreateTitleRequest { Name = "X", Type = TitleType.Movie, ReleaseYear = 2020 };

        await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.CreateAsync(request, 1));
    }

    [Fact]
    public async Task Create_SeriesWithRuntime_ThrowsBusinessRule()
    {
        var request = new CreateTitleRequest { Name = "X", Type = TitleType.Series, ReleaseYear = 2020, RuntimeMinutes = 50 };

        await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.CreateAsync(request, 1));
    }

    [Fact]
    public async Task Create_Duplicate_ThrowsConflict()
    {
        await _sut.CreateAsync(MovieRequest(), 1);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateAsync(MovieRequest(), 1));
    }

    [Fact]
    public async Task Create_UnknownGenre_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(MovieRequest(genreIds: 9999), 1));

    [Fact]
    public async Task Create_WithGenre_ReturnsDetailWithGenre()
    {
        var result = await _sut.CreateAsync(MovieRequest(genreIds: new[] { 3, 4 }), 1);

        Assert.Equal("Inception", result.Name);
        Assert.Contains("Toiminta", result.Genres);
        Assert.Contains("Scifi", result.Genres);
    }

    // ---------- Update ----------

    [Fact]
    public async Task Update_ChangesFieldsAndReplacesGenres()
    {
        var created = await _sut.CreateAsync(MovieRequest(genreIds: 3), 1);

        var updated = await _sut.UpdateAsync(created.Id, MovieRequest("Inception 2", 2012, 4), _user);

        Assert.Equal("Inception 2", updated.Name);
        Assert.Equal(2012, updated.ReleaseYear);
        Assert.Equal(new[] { "Scifi" }, updated.Genres);
    }

    [Fact]
    public async Task Update_UnknownTitle_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateAsync(999, MovieRequest(), _user));

    [Fact]
    public async Task Update_NotOwnerOrAdmin_ThrowsForbiddenAndKeepsData()
    {
        var created = await _sut.CreateAsync(MovieRequest(), 1);
        AuthorizationReturns(false);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _sut.UpdateAsync(created.Id, MovieRequest("Muutettu"), TestHelpers.MakeUser(2)));

        Assert.Equal("Inception", _db.Titles.Single().Name);
    }

    [Fact]
    public async Task Update_ChangingType_ThrowsBusinessRule()
    {
        var created = await _sut.CreateAsync(MovieRequest(), 1);
        var request = new CreateTitleRequest { Name = "Inception", Type = TitleType.Series, ReleaseYear = 2010 };

        await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.UpdateAsync(created.Id, request, _user));
    }

    [Fact]
    public async Task Update_CollidesWithAnotherTitle_ThrowsConflict()
    {
        await _sut.CreateAsync(MovieRequest("Inception", 2010), 1);
        var other = await _sut.CreateAsync(MovieRequest("Matrix", 1999), 1);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _sut.UpdateAsync(other.Id, MovieRequest("Inception", 2010), _user));
    }

    [Fact]
    public async Task Update_KeepingOwnNameAndYear_IsAllowed()
    {
        var created = await _sut.CreateAsync(MovieRequest("Inception", 2010), 1);

        var updated = await _sut.UpdateAsync(created.Id, MovieRequest("Inception", 2010, 3), _user);

        Assert.Contains("Toiminta", updated.Genres);
    }

    // ---------- Haku, suodatus, sivutus ----------

    [Fact]
    public async Task GetAll_SearchIsCaseInsensitive()
    {
        SeedCatalog();

        var result = await _sut.GetAllAsync(new TitleQuery { Search = "INCEP" });

        var item = Assert.Single(result.Items);
        Assert.Equal("Inception", item.Name);
    }

    [Fact]
    public async Task GetAll_FiltersByType()
    {
        SeedCatalog();

        var result = await _sut.GetAllAsync(new TitleQuery { Type = TitleType.Series });

        var item = Assert.Single(result.Items);
        Assert.Equal("Dark", item.Name);
    }

    [Fact]
    public async Task GetAll_FiltersByGenre()
    {
        SeedCatalog();

        var result = await _sut.GetAllAsync(new TitleQuery { GenreId = 3 });

        var item = Assert.Single(result.Items);
        Assert.Equal("Matrix", item.Name);
    }

    [Fact]
    public async Task GetAll_PagesResultsAndReportsTotal()
    {
        SeedCatalog();

        var result = await _sut.GetAllAsync(new TitleQuery { Page = 2, PageSize = 2 });

        Assert.Equal(3, result.TotalCount);
        var item = Assert.Single(result.Items);   // aakkosjärjestys: Dark, Inception | Matrix
        Assert.Equal("Matrix", item.Name);
    }

    [Fact]
    public async Task GetAll_IncludesAverageFromRatingService()
    {
        SeedCatalog();
        _ratings.GetAveragesAsync(Arg.Any<IReadOnlyCollection<int>>())
                .Returns(new Dictionary<int, double?> { { 1, 4.5 } });

        var result = await _sut.GetAllAsync(new TitleQuery());

        Assert.Equal(4.5, result.Items.Single(i => i.Id == 1).Average);
        Assert.Null(result.Items.Single(i => i.Id == 2).Average);
    }
}