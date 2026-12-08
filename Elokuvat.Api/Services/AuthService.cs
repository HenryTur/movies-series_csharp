using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class AuthService(AppDbContext db, ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await db.Users.AnyAsync(u => u.Username == request.Username))
            throw new ConflictException("Käyttäjätunnus on jo käytössä.");

        if (await db.Users.AnyAsync(u => u.Email == request.Email))
            throw new ConflictException("Sähköposti on jo käytössä.");

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User"
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return ToResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new InvalidCredentialsException("Virheellinen käyttäjätunnus tai salasana.");

        return ToResponse(user);
    }

    private AuthResponse ToResponse(User user)
    {
        var (token, expires) = tokens.CreateToken(user);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expires,
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role
        };
    }
}