using JobFit.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFit.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Job> Jobs { get; set; }
}