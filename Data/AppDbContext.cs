using Microsoft.EntityFrameworkCore;
using StudentApi.Domains.Student.Models;
using StudentApi.Domains.User.Models;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)  {}

    public DbSet<Student> Students => Set<Student>();
    public DbSet<User> Users => Set<User>();
}