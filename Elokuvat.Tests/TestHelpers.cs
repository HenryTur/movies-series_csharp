using System.Security.Claims;
using Elokuvat.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Tests;

public static class TestHelpers
{
    // Jokaiselle testille oma tyhjä muistitietokanta
    public static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    public static ClaimsPrincipal MakeUser(int id, string role = "User") =>
        new(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Role, role)
        }, "test"));
}