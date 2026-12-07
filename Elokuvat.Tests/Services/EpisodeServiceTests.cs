using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;

namespace Elokuvat.Tests.Services;

public class EpisodeServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly EpisodeService _sut;

    public EpisodeServiceTests()
    {
        _sut = new EpisodeService(_db);

        _db.Titles.AddRange(
            new Title { Id = 1, Name = "Inception", Type = TitleType.Movie, ReleaseYear = 2010, RuntimeMinutes = 148, CreatedByUserId = 1 },
            new Title { Id = 2, Name = "Dark", Type = TitleType.Series, ReleaseYear = 2017, CreatedByUserId = 1 });
        _db.SaveChanges();
    }

    private static CreateEpisodeRequest Request(int season = 1, int episode = 1) =>
        new() { SeasonNumber = season, EpisodeNumber = episode, Name = "Jakso", RuntimeMinutes = 50 };

    [Fact]
    public async Task Add_ToMovie_ThrowsBusinessRule()
        => await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.AddAsync(1, Request()));

    [Fact]
    public async Task Add_UnknownTitle_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _sut.AddAsync(999, Request()));

    [Fact]
    public async Task Add_DuplicateEpisodeNumber_ThrowsConflict()
    {
        await _sut.AddAsync(2, Request(1, 1));

        await Assert.ThrowsAsync<ConflictException>(() => _sut.AddAsync(2, Request(1, 1)));
    }

    [Fact]
    public async Task Add_SameEpisodeNumberInDifferentSeason_IsAllowed()
    {
        await _sut.AddAsync(2, Request(1, 1));

        var result = await _sut.AddAsync(2, Request(2, 1));

        Assert.Equal(2, result.SeasonNumber);
        Assert.Equal(2, _db.Episodes.Count());
    }
}