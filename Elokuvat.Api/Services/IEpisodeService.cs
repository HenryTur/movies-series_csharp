using System.Security.Claims;
using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface IEpisodeService
{
    Task<EpisodeDto> AddAsync(int titleId, CreateEpisodeRequest request, ClaimsPrincipal user);
}