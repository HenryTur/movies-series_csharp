using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Elokuvat.Api.Services;
using NSubstitute;

namespace Elokuvat.Tests.Services;

public class AuthServiceTests
{
    private readonly AppDbContext _db = TestHelpers.CreateDb();
    private readonly ITokenService _tokens = Substitute.For<ITokenService>();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _tokens.CreateToken(Arg.Any<User>()).Returns(("jwt-token", DateTime.UtcNow.AddHours(1)));
        _sut = new AuthService(_db, _tokens);
    }

    private static RegisterRequest Register(string username = "testi", string email = "t@example.com") =>
        new() { Username = username, Email = email, Password = "salasana123" };

    [Fact]
    public async Task Register_NewUser_SavesHashedPasswordAndUserRole()
    {
        var result = await _sut.RegisterAsync(Register());

        var user = Assert.Single(_db.Users);
        Assert.Equal("jwt-token", result.Token);
        Assert.Equal("User", user.Role);
        Assert.NotEqual("salasana123", user.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("salasana123", user.PasswordHash));
    }

    [Fact]
    public async Task Register_DuplicateUsername_ThrowsConflict()
    {
        await _sut.RegisterAsync(Register());

        await Assert.ThrowsAsync<ConflictException>(() =>
            _sut.RegisterAsync(Register(email: "toinen@example.com")));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsConflict()
    {
        await _sut.RegisterAsync(Register());

        await Assert.ThrowsAsync<ConflictException>(() =>
            _sut.RegisterAsync(Register(username: "toinen")));
    }

    [Fact]
    public async Task Login_CorrectCredentials_ReturnsToken()
    {
        await _sut.RegisterAsync(Register());

        var result = await _sut.LoginAsync(new LoginRequest { Username = "testi", Password = "salasana123" });

        Assert.Equal("jwt-token", result.Token);
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsInvalidCredentials()
    {
        await _sut.RegisterAsync(Register());

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _sut.LoginAsync(new LoginRequest { Username = "testi", Password = "vaara" }));
    }

    [Fact]
    public async Task Login_UnknownUser_ThrowsInvalidCredentials()
        => await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _sut.LoginAsync(new LoginRequest { Username = "ei-ole", Password = "salasana123" }));
}