using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class EpisodeService(AppDbContext db, IAuthorizationService authz) : IEpisodeService
{
    public async Task<EpisodeDto> AddAsync(int titleId, CreateEpisodeRequest request, ClaimsPrincipal user)
    {
        var title = await db.Titles.FindAsync(titleId)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        var auth = await authz.AuthorizeAsync(user, title, Policies.OwnerOrAdmin);
        if (!auth.Succeeded)
            throw new ForbiddenException("Vain teoksen lisääjä tai ylläpitäjä voi lisätä jaksoja.");

        if (title.Type != TitleType.Series)
            throw new BusinessRuleException("Jaksoja voi lisätä vain sarjalle.");

        var exists = await db.Episodes.AnyAsync(e =>
            e.TitleId == titleId &&
            e.SeasonNumber == request.SeasonNumber &&
            e.EpisodeNumber == request.EpisodeNumber);

        if (exists)
            throw new ConflictException("Tämä jakso on jo olemassa sarjassa.");

        var episode = new Episode
        {
            TitleId = titleId,
            SeasonNumber = request.SeasonNumber,
            EpisodeNumber = request.EpisodeNumber,
            Name = request.Name,
            RuntimeMinutes = request.RuntimeMinutes
        };

        db.Episodes.Add(episode);
        await db.SaveChangesAsync();

        return new EpisodeDto(episode.Id, episode.SeasonNumber, episode.EpisodeNumber,
            episode.Name, episode.RuntimeMinutes);
    }
}