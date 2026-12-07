using System.Security.Claims;
using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface ITitleService
{
    Task<IReadOnlyList<TitleListItem>> GetAllAsync();
    Task<TitleDetail> GetByIdAsync(int id);
    Task<TitleDetail> CreateAsync(CreateTitleRequest request, int userId);
    Task DeleteAsync(int id, ClaimsPrincipal user);
}