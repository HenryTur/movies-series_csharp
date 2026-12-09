using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class ReviewService(AppDbContext db, IAuthorizationService authz) : IReviewService
{
    public async Task<IReadOnlyList<ReviewDto>> GetForTitleAsync(int titleId)
    {
        if (!await db.Titles.AnyAsync(t => t.Id == titleId))
            throw new NotFoundException("Teosta ei löytynyt.");

        return await db.Reviews
            .AsNoTracking()
            .Where(r => r.TitleId == titleId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Id, r.Rating, r.Comment, r.User.Username, r.CreatedAt, r.UserId))
            .ToListAsync();
    }

    public async Task<ReviewDto> CreateAsync(int titleId, ClaimsPrincipal user, CreateReviewRequest request)
    {
        ValidateRating(request.Rating);

        if (!await db.Titles.AnyAsync(t => t.Id == titleId))
            throw new NotFoundException("Teosta ei löytynyt.");

        // Kohta 7: datasta riippuva policy (onko teos merkitty katsotuksi)
        var canReview = await authz.AuthorizeAsync(user, titleId, Policies.CanReview);
        if (!canReview.Succeeded)
            throw new ForbiddenException("Voit arvostella teoksen vasta, kun olet merkinnyt sen katsotuksi.");

        var userId = user.GetUserId();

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
        return new ReviewDto(review.Id, review.Rating, review.Comment, username, review.CreatedAt, userId);
    }

    public async Task<ReviewDto> UpdateAsync(int reviewId, ClaimsPrincipal user, CreateReviewRequest request)
    {
        ValidateRating(request.Rating);

        var review = await db.Reviews.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == reviewId)
            ?? throw new NotFoundException("Arvostelua ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, review);

        review.Rating = request.Rating;
        review.Comment = request.Comment;
        await db.SaveChangesAsync();

        return new ReviewDto(review.Id, review.Rating, review.Comment, review.User.Username, review.CreatedAt, review.UserId);
    }

    public async Task DeleteAsync(int reviewId, ClaimsPrincipal user)
    {
        var review = await db.Reviews.FindAsync(reviewId)
            ?? throw new NotFoundException("Arvostelua ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, review);

        db.Reviews.Remove(review);
        await db.SaveChangesAsync();
    }

    private async Task EnsureOwnerOrAdminAsync(ClaimsPrincipal user, Review review)
    {
        // Kohta 6: lupa selviää vasta, kun resurssi on haettu kannasta
        var result = await authz.AuthorizeAsync(user, review, Policies.OwnerOrAdmin);
        if (!result.Succeeded)
            throw new ForbiddenException("Vain arvostelun tekijä tai ylläpitäjä voi muokata tai poistaa arvostelun.");
    }

    private static void ValidateRating(int rating)
    {
        if (rating is < 1 or > 5)
            throw new BusinessRuleException("Arvosanan on oltava 1-5.");
    }
}