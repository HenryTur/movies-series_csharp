using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class GenreService(AppDbContext db) : IGenreService
{
    public async Task<IReadOnlyList<GenreDto>> GetAllAsync() =>
        await db.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new GenreDto(g.Id, g.Name))
            .ToListAsync();
}