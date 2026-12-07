using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class ReviewService(AppDbContext db) : IReviewService
{
    public async Task<IReadOnlyList<ReviewDto>> GetForTitleAsync(int titleId)
    {
        if (!await db.Titles.AnyAsync(t => t.Id == titleId))
            throw new NotFoundException("Teosta ei löytynyt.");

        // Projektio hakee käyttäjän nimen samassa kyselyssä (ei N+1:tä)
        return await db.Reviews
            .AsNoTracking()
            .Where(r => r.TitleId == titleId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Id, r.Rating, r.Comment, r.User.Username, r.CreatedAt))
            .ToListAsync();
    }

    public async Task<ReviewDto> CreateAsync(int titleId, int userId, CreateReviewRequest request)
    {
        if (request.Rating is < 1 or > 5)
            throw new BusinessRuleException("Arvosanan on oltava 1-5.");

        if (!await db.Titles.AnyAsync(t => t.Id == titleId))
            throw new NotFoundException("Teosta ei löytynyt.");

        if (await db.Reviews.AnyAsync(r => r.TitleId == titleId && r.UserId == userId))
            throw new ConflictException("Olet jo arvostellut tämän teoksen.");

        var review = new Review
        {
            TitleId = titleId,
            UserId = userId,
            Rating = request.Rating,
            Comment = request.Comment
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync();

        var username = await db.Users.Where(u => u.Id == userId).Select(u => u.Username).FirstAsync();
        return new ReviewDto(review.Id, review.Rating, review.Comment, username, review.CreatedAt);
    }
}