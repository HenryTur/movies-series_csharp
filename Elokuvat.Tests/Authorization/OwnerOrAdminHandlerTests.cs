using System.Security.Claims;
using Elokuvat.Api.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Elokuvat.Tests.Authorization;

public class OwnerOrAdminHandlerTests
{
    private sealed class FakeResource(int ownerId) : IOwnedResource
    {
        public int OwnerId => ownerId;
    }

    private static async Task<bool> RunAsync(ClaimsPrincipal user, IOwnedResource resource)
    {
        var requirement = new OwnerOrAdminRequirement();
        var context = new AuthorizationHandlerContext(new[] { requirement }, user, resource);
        await new OwnerOrAdminHandler().HandleAsync(context);
        return context.HasSucceeded;
    }

    [Fact]
    public async Task Owner_Succeeds()
        => Assert.True(await RunAsync(TestHelpers.MakeUser(5), new FakeResource(5)));

    [Fact]
    public async Task OtherUser_Fails()
        => Assert.False(await RunAsync(TestHelpers.MakeUser(6), new FakeResource(5)));

    [Fact]
    public async Task Admin_SucceedsEvenWhenNotOwner()
        => Assert.True(await RunAsync(TestHelpers.MakeUser(99, "Admin"), new FakeResource(5)));

    [Fact]
    public async Task UserWithoutIdClaim_Fails()
        => Assert.False(await RunAsync(new ClaimsPrincipal(new ClaimsIdentity()), new FakeResource(5)));
}