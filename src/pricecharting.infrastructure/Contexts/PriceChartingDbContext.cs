using Microsoft.EntityFrameworkCore;
using pricecharting.infrastructure.Configurations;

namespace pricecharting.infrastructure.Contexts;

public class PriceChartingDbContext(DbContextOptions<PriceChartingDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PriceChartingDbContext).Assembly);
    }
}