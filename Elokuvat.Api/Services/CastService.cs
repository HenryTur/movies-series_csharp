using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class CastService(AppDbContext db, IAuthorizationService authz) : ICastService
{
    public async Task<CastDto> AddAsync(int titleId, AddCastRequest request, ClaimsPrincipal user)
    {
        var title = await db.Titles.FindAsync(titleId)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, title);

        var actor = await db.Actors.FindAsync(request.ActorId)
            ?? throw new NotFoundException("Näyttelijää ei löytynyt.");

        if (await db.Roles.AnyAsync(r => r.TitleId == titleId && r.ActorId == request.ActorId))
            throw new ConflictException("Näyttelijä on jo tämän teoksen näyttelijälistalla.");

        db.Roles.Add(new Role
        {
            TitleId = titleId,
            ActorId = actor.Id,
            CharacterName = request.CharacterName.Trim()
        });
        await db.SaveChangesAsync();

        return new CastDto(actor.Id, actor.Name, request.CharacterName.Trim());
    }

    public async Task RemoveAsync(int titleId, int actorId, ClaimsPrincipal user)
    {
        var title = await db.Titles.FindAsync(titleId)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, title);

        var role = await db.Roles.FindAsync(titleId, actorId)
            ?? throw new NotFoundException("Roolia ei löytynyt.");

        db.Roles.Remove(role);
        await db.SaveChangesAsync();
    }

    private async Task EnsureOwnerOrAdminAsync(ClaimsPrincipal user, Title title)
    {
        var result = await authz.AuthorizeAsync(user, title, Policies.OwnerOrAdmin);
        if (!result.Succeeded)
            throw new ForbiddenException("Vain teoksen lisääjä tai ylläpitäjä voi muokata näyttelijälistaa.");
    }
}