using InsecureStore.Models;
using Microsoft.EntityFrameworkCore;

namespace InsecureStore.Data;

public class InsecureStoreContext : DbContext
{
    public InsecureStoreContext(DbContextOptions<InsecureStoreContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Order> Orders => Set<Order>();
}
