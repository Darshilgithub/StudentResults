using Microsoft.EntityFrameworkCore;
using StudentResults.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentResults.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Result> Results => Set<Result>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure RollNumber is unique
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.RollNumber)
                .IsUnique();

            // Ensure each student-course result is unique
            modelBuilder.Entity<Result>()
                .HasIndex(r => new { r.StudentId, r.CourseId })
                .IsUnique();

            // Map DateOfBirth to MySQL-compatible datetime
            modelBuilder.Entity<Student>()
                .Property(s => s.DateOfBirth)
                .HasColumnType("datetime");

            // Seed sample courses
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Mathematics", Code = "MATH101", Credits = 4 },
                new Course { Id = 2, Title = "Physics", Code = "PHY101", Credits = 4 },
                new Course { Id = 3, Title = "Computer Science", Code = "CS101", Credits = 3 }
            );
        }
    }
}
