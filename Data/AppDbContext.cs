using JobFit.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFit.Data;

// Veza između C# koda i baze
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Tablica Jobs
    public DbSet<Job> Jobs { get; set; }
}