using Microsoft.EntityFrameworkCore;
using JobAppPortalApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace JobAppPortalApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<MyAppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<JobPosition> JobPositions { get; set; }
        public DbSet<Applicant> Applicants { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JobPosition>()
                .Property(p => p.Salary)
                .HasColumnType("decimal(18,2)");
        }

    }
}
