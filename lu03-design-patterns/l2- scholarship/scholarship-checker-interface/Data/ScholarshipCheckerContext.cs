using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ScholarshipChecker.Models;

namespace ScholarshipChecker.Data
{
    public class ScholarshipCheckerContext : DbContext
    {
        public ScholarshipCheckerContext (DbContextOptions<ScholarshipCheckerContext> options)
            : base(options)
        {
        }

        public DbSet<ScholarshipChecker.Models.ScholarshipApplication> ScholarshipApplication { get; set; } = default!;
    }
}
