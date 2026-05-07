using API_Training.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace API_Training.Infrastructure.Persintence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Productos => Set<Product>();
}
