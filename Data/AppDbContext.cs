using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentApp.Models;

namespace StudentApp.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>().HasData(
            Enumerable.Range(1, 12).Select(i => new Student
            {
                Id = i,
                FirstName = $"Аты{i}",
                LastName = $"Тегі{i}",
                Specialty = i % 2 == 0 ? "Ақпараттық жүйелер" : "Бағдарламалық жасақтама"
            }));
    }
}