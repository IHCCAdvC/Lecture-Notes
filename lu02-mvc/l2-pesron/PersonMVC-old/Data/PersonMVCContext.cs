using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PersonMVC.Models;

namespace PersonMVC.Data
{
    public class PersonMVCContext : DbContext
    {
        public PersonMVCContext (DbContextOptions<PersonMVCContext> options)
            : base(options)
        {
        }

        public DbSet<PersonMVC.Models.Person> Person { get; set; } = default!;
        public DbSet<PersonMVC.Models.Student> Student { get; set; } = default!;

    }
}
