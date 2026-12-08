using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface IGenreService
{
    Task<IReadOnlyList<GenreDto>> GetAllAsync();
}