using System.Security.Claims;
using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetForTitleAsync(int titleId);
    Task<ReviewDto> CreateAsync(int titleId, ClaimsPrincipal user, CreateReviewRequest request);
    Task<ReviewDto> UpdateAsync(int reviewId, ClaimsPrincipal user, CreateReviewRequest request);
    Task DeleteAsync(int reviewId, ClaimsPrincipal user);
}