using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class TitleService(AppDbContext db, IAuthorizationService authz) : ITitleService
{
    public async Task<IReadOnlyList<TitleListItem>> GetAllAsync() =>
        // Projektio: yksi SQL-kysely, arvostelumäärä lasketaan kannassa, ei N+1:tä
        await db.Titles
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new TitleListItem(t.Id, t.Name, t.Type, t.ReleaseYear, t.Reviews.Count))
            .ToListAsync();

    public async Task<TitleDetail> GetByIdAsync(int id)
    {
        // Eager loading: kaikki liittyvä data haetaan Include-kutsuilla etukäteen
        var title = await db.Titles
            .AsNoTracking()
            .AsSplitQuery()
            .Include(t => t.Genres)
            .Include(t => t.Episodes)
            .Include(t => t.Roles).ThenInclude(r => r.Actor)
            .FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        return ToDetail(title);
    }

    public async Task<TitleDetail> CreateAsync(CreateTitleRequest request, int userId)
    {
        if (request.Type == TitleType.Movie && request.RuntimeMinutes is null)
            throw new BusinessRuleException("Elokuvalle on annettava kesto.");

        if (request.Type == TitleType.Series && request.RuntimeMinutes is not null)
            throw new BusinessRuleException("Sarjalla ei ole omaa kestoa, kesto tulee jaksoista.");

        if (await db.Titles.AnyAsync(t => t.Name == request.Name && t.ReleaseYear == request.ReleaseYear))
            throw new ConflictException("Sama teos samalta vuodelta on jo katalogissa.");

        var genreIds = request.GenreIds.Distinct().ToList();
        var genres = await db.Genres.Where(g => genreIds.Contains(g.Id)).ToListAsync();
        if (genres.Count != genreIds.Count)
            throw new NotFoundException("Yhtä tai useampaa genreä ei löytynyt.");

        var title = new Title
        {
            Name = request.Name,
            Type = request.Type,
            ReleaseYear = request.ReleaseYear,
            RuntimeMinutes = request.RuntimeMinutes,
            CreatedByUserId = userId,
            Genres = genres
        };

        db.Titles.Add(title);
        await db.SaveChangesAsync();

        return await GetByIdAsync(title.Id);
    }

    private static TitleDetail ToDetail(Title t) => new(
        t.Id, t.Name, t.Type, t.ReleaseYear, t.RuntimeMinutes,
        t.Genres.Select(g => g.Name).ToList(),
        t.Episodes.OrderBy(e => e.SeasonNumber).ThenBy(e => e.EpisodeNumber)
            .Select(e => new EpisodeDto(e.Id, e.SeasonNumber, e.EpisodeNumber, e.Name, e.RuntimeMinutes)).ToList(),
        t.Roles.Select(r => new CastDto(r.ActorId, r.Actor.Name, r.CharacterName)).ToList());

    public async Task DeleteAsync(int id, ClaimsPrincipal user)
    {
        var title = await db.Titles.FindAsync(id)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        var result = await authz.AuthorizeAsync(user, title, Policies.OwnerOrAdmin);
        if (!result.Succeeded)
            throw new ForbiddenException("Vain teoksen lisääjä tai ylläpitäjä voi poistaa teoksen.");

        db.Titles.Remove(title);
        await db.SaveChangesAsync();
    }
}