using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Elokuvat.Api.Authorization;

public class OwnerOrAdminRequirement : IAuthorizationRequirement { }

public class OwnerOrAdminHandler : AuthorizationHandler<OwnerOrAdminRequirement, IOwnedResource>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OwnerOrAdminRequirement requirement,
        IOwnedResource resource)
    {
        var idClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isOwner = int.TryParse(idClaim, out var userId) && userId == resource.OwnerId;

        if (isOwner || context.User.IsInRole("Admin"))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}