using Elokuvat.Api.Dtos;

namespace Elokuvat.Api.Services;

public interface IActorService
{
    Task<IReadOnlyList<ActorDto>> GetAllAsync();
    Task<ActorDto> CreateAsync(CreateActorRequest request);
}