using Microsoft.EntityFrameworkCore;

public class PersonMVCContext(DbContextOptions<PersonMVCContext> options) : DbContext(options)
{
    public DbSet<PersonMVC.Models.Person> Person { get; set; } = default!;
}
