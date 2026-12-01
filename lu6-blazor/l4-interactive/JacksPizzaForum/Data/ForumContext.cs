using JacksPizzaForum.Model;
using Microsoft.EntityFrameworkCore;

namespace JacksPizzaForum.Data;

public class ForumContext(DbContextOptions<ForumContext> options) : DbContext(options)
{
    public DbSet<Forum> Forums { get; set; }
    public DbSet<Post> Posts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Post>()
            .HasOne(p => p.Forum)
            .WithMany(f => f.Posts)
            .HasForeignKey(p => p.ForumId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
