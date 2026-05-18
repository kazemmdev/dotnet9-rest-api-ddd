using Microsoft.EntityFrameworkCore;
using StudentApi.Domains.Student.Models;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)  {}

    public DbSet<Student> Students => Set<Student>();
}