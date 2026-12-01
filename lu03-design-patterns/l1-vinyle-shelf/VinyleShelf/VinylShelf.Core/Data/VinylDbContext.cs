using Microsoft.EntityFrameworkCore;
using VinylShelf.Core.Models;

namespace VinylShelf.Core.Data;

public class VinylDbContext : DbContext
{
    public VinylDbContext(DbContextOptions<VinylDbContext> options) : base(options) { }

    public DbSet<VinylRecord> Records => Set<VinylRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VinylRecord>().HasData(
            new VinylRecord
            {
                Id = Guid.NewGuid(),
                Title = "Weezer (The Blue Album)",
                Artist = "Weezer",
                Genre = Genre.Rock,
                ReleaseYear = 1994
            },
            new VinylRecord
            {
                Id = Guid.NewGuid(),
                Title = "Weezer (The Green Album)",
                Artist = "Weezer",
                Genre = Genre.Rock,
                ReleaseYear = 2001
            },
            new VinylRecord
            {
                Id = Guid.NewGuid(),
                Title = "Weezer (The Teal Album)",
                Artist = "Weezer",
                Genre = Genre.Pop,
                ReleaseYear = 2019,
                RuntimeMinutes = 36
            }
        );
    }

}