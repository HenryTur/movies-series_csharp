using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface IRatingService
{
    Task<RatingDto> GetForTitleAsync(int titleId);

    Task<Dictionary<int, double?>> GetAveragesAsync(IReadOnlyCollection<int> titleIds);
}