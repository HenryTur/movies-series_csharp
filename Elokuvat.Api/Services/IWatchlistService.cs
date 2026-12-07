using System.Security.Claims;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Models;

namespace Elokuvat.Api.Services;

public interface IWatchlistService
{
    Task<IReadOnlyList<WatchlistItemDto>> GetMineAsync(int userId);
    Task<WatchlistItemDto> AddAsync(int userId, int titleId);
    Task<WatchlistItemDto> UpdateStatusAsync(int id, ClaimsPrincipal user, WatchStatus status);
    Task DeleteAsync(int id, ClaimsPrincipal user);
}