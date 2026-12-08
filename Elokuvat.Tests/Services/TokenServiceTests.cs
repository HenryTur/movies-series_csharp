using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Elokuvat.Tests.Services;

public class TokenServiceTests
{
    private const string Key = "testiavain-joka-on-vahintaan-32-merkkia-pitka";

    private static JwtOptions Options(string key = Key) => new()
    {
        Key = key, Issuer = "test-issuer", Audience = "test-audience", ExpiresMinutes = 60
    };

    private static TokenValidationParameters Validation(string key = Key) => new()
    {
        ValidIssuer = "test-issuer",
        ValidAudience = "test-audience",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };

    private static readonly User TestUser = new() { Id = 5, Username = "testi", Role = "Admin" };

    [Fact]
    public void CreateToken_ContainsUserIdNameAndRole()
    {
        var sut = new TokenService(Microsoft.Extensions.Options.Options.Create(Options()));

        var (token, _) = sut.CreateToken(TestUser);
        var principal = new JwtSecurityTokenHandler().ValidateToken(token, Validation(), out _);

        Assert.Equal("5", principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal("testi", principal.FindFirstValue(ClaimTypes.Name));
        Assert.True(principal.IsInRole("Admin"));
    }

    [Fact]
    public void CreateToken_ExpiresAfterConfiguredMinutes()
    {
        var sut = new TokenService(Microsoft.Extensions.Options.Options.Create(Options()));

        var (_, expiresAt) = sut.CreateToken(TestUser);

        Assert.InRange(expiresAt, DateTime.UtcNow.AddMinutes(59), DateTime.UtcNow.AddMinutes(61));
    }

    [Fact]
    public void CreateToken_IsRejectedWithWrongKey()
    {
        var sut = new TokenService(Microsoft.Extensions.Options.Options.Create(Options()));
        var (token, _) = sut.CreateToken(TestUser);

        Assert.ThrowsAny<SecurityTokenException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(
                token, Validation("toinen-avain-joka-on-myos-yli-32-merkkia-pitka"), out _));
    }
}