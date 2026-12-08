using Elokuvat.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Elokuvat.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Title> Titles => Set<Title>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.Email).HasMaxLength(200).IsRequired();
        });

        b.Entity<Title>(e =>
        {
            e.Property(t => t.Name).HasMaxLength(200).IsRequired();

            e.HasOne(t => t.CreatedBy)
             .WithMany()
             .HasForeignKey(t => t.CreatedByUserId)
             .OnDelete(DeleteBehavior.Restrict);

            // n:m ilman välimallia
            e.HasMany(t => t.Genres).WithMany(g => g.Titles);
        });

        b.Entity<Episode>(e =>
        {
            e.HasOne(x => x.Title).WithMany(t => t.Episodes)
             .HasForeignKey(x => x.TitleId).OnDelete(DeleteBehavior.Cascade);

            // jakson numero on ainutkertainen sarjan sisällä
            e.HasIndex(x => new { x.TitleId, x.SeasonNumber, x.EpisodeNumber }).IsUnique();
        });

        // n:m välimallilla (yhdistetty pääavain)
        b.Entity<Role>(e =>
        {
            e.HasKey(r => new { r.TitleId, r.ActorId });
            e.HasOne(r => r.Title).WithMany(t => t.Roles).HasForeignKey(r => r.TitleId);
            e.HasOne(r => r.Actor).WithMany(a => a.Roles).HasForeignKey(r => r.ActorId);
        });

        b.Entity<Review>(e =>
        {
            e.HasOne(r => r.User).WithMany(u => u.Reviews)
             .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Title).WithMany(t => t.Reviews)
             .HasForeignKey(r => r.TitleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<WatchlistItem>(e =>
        {
            e.HasOne(w => w.User).WithMany(u => u.WatchlistItems)
             .HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(w => w.Title).WithMany()
             .HasForeignKey(w => w.TitleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Draama" },
            new Genre { Id = 2, Name = "Komedia" },
            new Genre { Id = 3, Name = "Toiminta" },
            new Genre { Id = 4, Name = "Scifi" },
            new Genre { Id = 5, Name = "Kauhu" },
            new Genre { Id = 6, Name = "Fantasia" },
            new Genre { Id = 7, Name = "Seikkailu" });
    }
}