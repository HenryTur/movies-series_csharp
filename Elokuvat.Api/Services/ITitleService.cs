using System.Security.Claims;
using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface ITitleService
{
    Task<PagedResult<TitleListItem>> GetAllAsync(TitleQuery query);
    Task<TitleDetail> GetByIdAsync(int id);
    Task<TitleDetail> CreateAsync(CreateTitleRequest request, int userId);
    Task<TitleDetail> UpdateAsync(int id, CreateTitleRequest request, ClaimsPrincipal user);
    Task DeleteAsync(int id, ClaimsPrincipal user);
}