using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Services.Rating;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class RatingService(AppDbContext db, IRatingCalculator calculator) : IRatingService
{
    public async Task<RatingDto> GetForTitleAsync(int titleId)
    {
        if (!await db.Titles.AnyAsync(t => t.Id == titleId))
            throw new NotFoundException("Teosta ei löytynyt.");

        // Yksi kysely: arvosana ja arvostelijan arvostelumäärä haetaan yhdessä (ei N+1:tä)
        var entries = await db.Reviews
            .AsNoTracking()
            .Where(r => r.TitleId == titleId)
            .Select(r => new RatingEntry(r.Rating, r.User.Reviews.Count))
            .ToListAsync();

        return new RatingDto(titleId, calculator.Calculate(entries), entries.Count);
    }

    public async Task<Dictionary<int, double?>> GetAveragesAsync(IReadOnlyCollection<int> titleIds)
    {
        // Yksi kysely kaikille teoksille
        var rows = await db.Reviews
            .AsNoTracking()
            .Where(r => titleIds.Contains(r.TitleId))
            .Select(r => new { r.TitleId, r.Rating, ReviewerReviewCount = r.User.Reviews.Count })
            .ToListAsync();

        return rows
            .GroupBy(r => r.TitleId)
            .ToDictionary(
                g => g.Key,
                g => calculator.Calculate(g.Select(x => new RatingEntry(x.Rating, x.ReviewerReviewCount)).ToList()));
    }
}