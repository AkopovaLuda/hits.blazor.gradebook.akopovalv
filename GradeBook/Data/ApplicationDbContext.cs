using GradeBook.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GradeBook.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Иванова Анна" },
                new Student { Id = 2, Name = "Петров Илья" },
                new Student { Id = 3, Name = "Смирнова Мария" },
                new Student { Id = 4, Name = "Кузнецов Артём" },
                new Student { Id = 5, Name = "Попова Дарья" });

            builder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "ООП C#" },
                new Course { Id = 2, Title = "Базы данных" });
        }
    }
}