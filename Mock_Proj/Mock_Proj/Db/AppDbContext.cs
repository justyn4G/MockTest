//namespace Mock_Proj.Db;

using Microsoft.EntityFrameworkCore;
using Mock_Proj.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Example table (you can change this later)
    public DbSet<Student> Students { get; set; }
}

