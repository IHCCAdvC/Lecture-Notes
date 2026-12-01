using Microsoft.EntityFrameworkCore;

public class PersonMVCContext(DbContextOptions<PersonMVCContext> options) : DbContext(options)
{
    public DbSet<PersonMVC.Models.Person> Person { get; set; } = default!;
    public DbSet<PersonMVC.Models.Student> Student { get; set; } = default!;
}
