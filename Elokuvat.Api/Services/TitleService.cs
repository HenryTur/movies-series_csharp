using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class TitleService(AppDbContext db, IAuthorizationService authz, IRatingService ratings) : ITitleService
{
    public async Task<PagedResult<TitleListItem>> GetAllAsync(TitleQuery q)
    {
        var query = db.Titles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var search = q.Search.Trim().ToLower();
            query = query.Where(t => t.Name.ToLower().Contains(search));
        }

        if (q.Type is not null)
            query = query.Where(t => t.Type == q.Type);

        if (q.GenreId is not null)
            query = query.Where(t => t.Genres.Any(g => g.Id == q.GenreId));

        var total = await query.CountAsync();

        var page = await query
            .OrderBy(t => t.Name)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(t => new { t.Id, t.Name, t.Type, t.ReleaseYear, ReviewCount = t.Reviews.Count })
            .ToListAsync();

        // Yksi lisäkysely koko sivun keskiarvoille (ei N+1:tä)
        var averages = await ratings.GetAveragesAsync(page.Select(p => p.Id).ToList());

        var items = page
            .Select(p => new TitleListItem(p.Id, p.Name, p.Type, p.ReleaseYear, p.ReviewCount, averages.GetValueOrDefault(p.Id)))
            .ToList();

        return new PagedResult<TitleListItem>(items, q.Page, q.PageSize, total);
    }

    public async Task<TitleDetail> GetByIdAsync(int id)
    {
        var title = await db.Titles
            .AsNoTracking()
            .AsSplitQuery()
            .Include(t => t.Genres)
            .Include(t => t.Episodes)
            .Include(t => t.Roles).ThenInclude(r => r.Actor)
            .FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        var averages = await ratings.GetAveragesAsync(new[] { id });

        return ToDetail(title, averages.GetValueOrDefault(id));
    }

    public async Task<TitleDetail> CreateAsync(CreateTitleRequest request, int userId)
    {
        ValidateRuntime(request);

        if (await db.Titles.AnyAsync(t => t.Name == request.Name && t.ReleaseYear == request.ReleaseYear))
            throw new ConflictException("Sama teos samalta vuodelta on jo katalogissa.");

        var genres = await ResolveGenresAsync(request.GenreIds);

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

    public async Task<TitleDetail> UpdateAsync(int id, CreateTitleRequest request, ClaimsPrincipal user)
    {
        var title = await db.Titles.Include(t => t.Genres).FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, title, "Vain teoksen lisääjä tai ylläpitäjä voi muokata teosta.");

        if (request.Type != title.Type)
            throw new BusinessRuleException("Teoksen tyyppiä ei voi muuttaa.");

        ValidateRuntime(request);

        if (await db.Titles.AnyAsync(t => t.Id != id && t.Name == request.Name && t.ReleaseYear == request.ReleaseYear))
            throw new ConflictException("Sama teos samalta vuodelta on jo katalogissa.");

        var genres = await ResolveGenresAsync(request.GenreIds);

        title.Name = request.Name;
        title.ReleaseYear = request.ReleaseYear;
        title.RuntimeMinutes = request.RuntimeMinutes;
        title.Genres.Clear();
        foreach (var genre in genres)
            title.Genres.Add(genre);

        await db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id, ClaimsPrincipal user)
    {
        var title = await db.Titles.FindAsync(id)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, title, "Vain teoksen lisääjä tai ylläpitäjä voi poistaa teoksen.");

        db.Titles.Remove(title);
        await db.SaveChangesAsync();
    }

    private static void ValidateRuntime(CreateTitleRequest request)
    {
        if (request.Type == TitleType.Movie && request.RuntimeMinutes is null)
            throw new BusinessRuleException("Elokuvalle on annettava kesto.");

        if (request.Type == TitleType.Series && request.RuntimeMinutes is not null)
            throw new BusinessRuleException("Sarjalla ei ole omaa kestoa, kesto tulee jaksoista.");
    }

    private async Task<List<Genre>> ResolveGenresAsync(IEnumerable<int> requestedIds)
    {
        var ids = requestedIds.Distinct().ToList();
        var genres = await db.Genres.Where(g => ids.Contains(g.Id)).ToListAsync();

        if (genres.Count != ids.Count)
            throw new NotFoundException("Yhtä tai useampaa genreä ei löytynyt.");

        return genres;
    }

    private async Task EnsureOwnerOrAdminAsync(ClaimsPrincipal user, Title title, string message)
    {
        var result = await authz.AuthorizeAsync(user, title, Policies.OwnerOrAdmin);
        if (!result.Succeeded)
            throw new ForbiddenException(message);
    }

    private static TitleDetail ToDetail(Title t, double? average) => new(
        t.Id, t.Name, t.Type, t.ReleaseYear, t.RuntimeMinutes,
        t.Genres.Select(g => g.Name).ToList(),
        t.Episodes.OrderBy(e => e.SeasonNumber).ThenBy(e => e.EpisodeNumber)
            .Select(e => new EpisodeDto(e.Id, e.SeasonNumber, e.EpisodeNumber, e.Name, e.RuntimeMinutes)).ToList(),
        t.Roles.Select(r => new CastDto(r.ActorId, r.Actor.Name, r.CharacterName)).ToList(),
        average,
        t.CreatedByUserId);
}