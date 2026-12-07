using Elokuvat.Api.Authorization;

namespace Elokuvat.Api.Models;

public class Title : IOwnedResource
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TitleType Type { get; set; }
    public int ReleaseYear { get; set; }
    public int? RuntimeMinutes { get; set; }   // elokuvalle

    public int CreatedByUserId { get; set; }
    public User CreatedBy { get; set; } = null!;

    public ICollection<Episode> Episodes { get; set; } = new List<Episode>();      // 1:n
    public ICollection<Review> Reviews { get; set; } = new List<Review>();         // 1:n
    public ICollection<Genre> Genres { get; set; } = new List<Genre>();            // n:m ilman välimallia
    public ICollection<Role> Roles { get; set; } = new List<Role>();               // n:m välimallilla

    int IOwnedResource.OwnerId => CreatedByUserId;
}