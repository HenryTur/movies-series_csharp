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
    private readonly TitleService _sut;

    public TitleServiceTests()
    {
        _sut = new TitleService(_db, Substitute.For<IAuthorizationService>());

        _db.Users.Add(new User { Id = 1, Username = "testi", Email = "t@example.com", PasswordHash = "x" });
        _db.Genres.AddRange(
            new Genre { Id = 3, Name = "Toiminta" },
            new Genre { Id = 4, Name = "Scifi" });
        _db.SaveChanges();
    }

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
        var request = new CreateTitleRequest { Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148 };
        await _sut.CreateAsync(request, 1);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateAsync(request, 1));
    }

    [Fact]
    public async Task Create_UnknownGenre_ThrowsNotFound()
    {
        var request = new CreateTitleRequest
        {
            Name = "X", Type = TitleType.Movie, ReleaseYear = 2020, RuntimeMinutes = 90,
            GenreIds = new List<int> { 9999 }
        };

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(request, 1));
    }

    [Fact]
    public async Task Create_WithGenre_ReturnsDetailWithGenre()
    {
        var request = new CreateTitleRequest
        {
            Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148,
            GenreIds = new List<int> { 3, 4 }
        };

        var result = await _sut.CreateAsync(request, 1);

        Assert.Equal("Inception", result.Name);
        Assert.Contains("Toiminta", result.Genres);
        Assert.Contains("Scifi", result.Genres);
    }
}