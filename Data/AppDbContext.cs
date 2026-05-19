using Microsoft.EntityFrameworkCore;
using StudentApi.Domains.Student.Models;
using StudentApi.Domains.User.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<User> Users => Set<User>();
}