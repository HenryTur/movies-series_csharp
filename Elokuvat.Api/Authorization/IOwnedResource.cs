namespace Elokuvat.Api.Authorization;

public interface IOwnedResource
{
    int OwnerId { get; }
}