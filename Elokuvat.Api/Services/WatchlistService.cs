using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class WatchlistService(AppDbContext db, IAuthorizationService authz) : IWatchlistService
{
    public async Task<IReadOnlyList<WatchlistItemDto>> GetMineAsync(int userId) =>
        await db.WatchlistItems
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderBy(w => w.Title.Name)
            .Select(w => new WatchlistItemDto(w.Id, w.TitleId, w.Title.Name, w.Status, w.Title.Type, w.Title.ReleaseYear))
            .ToListAsync();

    public async Task<WatchlistItemDto> AddAsync(int userId, int titleId)
    {
        var title = await db.Titles.AsNoTracking().FirstOrDefaultAsync(t => t.Id == titleId)
            ?? throw new NotFoundException("Teosta ei löytynyt.");

        if (await db.WatchlistItems.AnyAsync(w => w.UserId == userId && w.TitleId == titleId))
            throw new ConflictException("Teos on jo katselulistallasi.");

        var item = new WatchlistItem { UserId = userId, TitleId = titleId };
        db.WatchlistItems.Add(item);
        await db.SaveChangesAsync();

        return new WatchlistItemDto(item.Id, title.Id, title.Name, item.Status, title.Type, title.ReleaseYear);
    }

    public async Task<WatchlistItemDto> UpdateStatusAsync(int id, ClaimsPrincipal user, WatchStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new BusinessRuleException("Tuntematon katselutila.");

        var item = await db.WatchlistItems.Include(w => w.Title).FirstOrDefaultAsync(w => w.Id == id)
            ?? throw new NotFoundException("Katselulistan merkintää ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, item);

        item.Status = status;
        await db.SaveChangesAsync();

        return new WatchlistItemDto(item.Id, item.TitleId, item.Title.Name, item.Status, item.Title.Type, item.Title.ReleaseYear);
    }

    public async Task DeleteAsync(int id, ClaimsPrincipal user)
    {
        var item = await db.WatchlistItems.FindAsync(id)
            ?? throw new NotFoundException("Katselulistan merkintää ei löytynyt.");

        await EnsureOwnerOrAdminAsync(user, item);

        db.WatchlistItems.Remove(item);
        await db.SaveChangesAsync();
    }

    private async Task EnsureOwnerOrAdminAsync(ClaimsPrincipal user, WatchlistItem item)
    {
        var result = await authz.AuthorizeAsync(user, item, Policies.OwnerOrAdmin);
        if (!result.Succeeded)
            throw new ForbiddenException("Vain merkinnän omistaja tai ylläpitäjä voi muokata tai poistaa sen.");
    }
}