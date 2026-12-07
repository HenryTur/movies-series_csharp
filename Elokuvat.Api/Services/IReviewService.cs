using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetForTitleAsync(int titleId);
    Task<ReviewDto> CreateAsync(int titleId, int userId, CreateReviewRequest request);
}