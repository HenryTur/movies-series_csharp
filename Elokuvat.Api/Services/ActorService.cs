using Elokuvat.Api.Data;
using Elokuvat.Api.Dtos;
using Elokuvat.Api.Exceptions;
using Elokuvat.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Services;

public class ActorService(AppDbContext db) : IActorService
{
    public async Task<IReadOnlyList<ActorDto>> GetAllAsync() =>
        await db.Actors
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new ActorDto(a.Id, a.Name))
            .ToListAsync();

    public async Task<ActorDto> CreateAsync(CreateActorRequest request)
    {
        var name = request.Name.Trim();

        if (await db.Actors.AnyAsync(a => a.Name.ToLower() == name.ToLower()))
            throw new ConflictException("Tämän niminen näyttelijä on jo olemassa.");

        var actor = new Actor { Name = name };
        db.Actors.Add(actor);
        await db.SaveChangesAsync();

        return new ActorDto(actor.Id, actor.Name);
    }
}