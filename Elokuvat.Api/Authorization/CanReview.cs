using System.Security.Claims;
using Elokuvat.Api.Data;
using Elokuvat.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Authorization;

public class CanReviewRequirement : IAuthorizationRequirement { }

// Resurssina on teoksen id (int)
public class CanReviewHandler(AppDbContext db) : AuthorizationHandler<CanReviewRequirement, int>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanReviewRequirement requirement,
        int titleId)
    {
        var idClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId))
            return;

        var hasWatched = await db.WatchlistItems.AnyAsync(w =>
            w.UserId == userId &&
            w.TitleId == titleId &&
            w.Status == WatchStatus.Watched);

        if (hasWatched)
            context.Succeed(requirement);
    }
}