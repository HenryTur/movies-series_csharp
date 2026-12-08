using System.Security.Claims;
using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface ICastService
{
    Task<CastDto> AddAsync(int titleId, AddCastRequest request, ClaimsPrincipal user);
    Task RemoveAsync(int titleId, int actorId, ClaimsPrincipal user);
}