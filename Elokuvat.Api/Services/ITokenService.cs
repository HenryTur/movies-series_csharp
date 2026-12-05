using Elokuvat.Api.Models;

namespace Elokuvat.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}