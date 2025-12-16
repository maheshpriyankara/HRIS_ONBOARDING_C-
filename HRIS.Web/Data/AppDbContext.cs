using HRIS.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HRIS.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<Candidate> Candidates => Set<Candidate>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Job entity
            modelBuilder.Entity<Job>()
                .Property(j => j.RequiredSkills)
                .HasConversion(
                    v => v ?? string.Empty, // Convert from string to string (handle null)
                    v => v ?? string.Empty  // Convert to string (handle null)
                );

            // Configure Candidate entity
            modelBuilder.Entity<Candidate>()
                .Property(c => c.Skills)
                .HasConversion(
                    v => v ?? string.Empty,
                    v => v ?? string.Empty
                );

            modelBuilder.Entity<Candidate>()
                .Property(c => c.SkillsFound)
                .HasConversion(
                    v => v ?? string.Empty,
                    v => v ?? string.Empty
                );

            // Configure relationships
            modelBuilder.Entity<Candidate>()
                .HasOne(c => c.Job)
                .WithMany(j => j.Candidates)
                .HasForeignKey(c => c.JobId)
                .OnDelete(DeleteBehavior.SetNull); // Set null on delete
        }
    }
}