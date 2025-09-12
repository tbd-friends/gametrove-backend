using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using pricecharting.infrastructure.Contexts;
using pricecharting.shared;
using shared_kernel.Contracts;

namespace pricecharting.infrastructure;

public static class ApplicationHostBuilderExtensions
{
    public static THostBuilder AddInfrastructure<THostBuilder>(this THostBuilder builder)
        where THostBuilder : IHostApplicationBuilder
    {
        builder.Services.AddMemoryCache();

        builder.Services.AddPooledDbContextFactory<PriceChartingDbContext>((provider, configure) =>
        {
            configure.UseSqlServer(builder.Configuration.GetConnectionString("gametracking-work"))
                .LogTo(Console.WriteLine);
        });

        builder.Services.AddScoped<PriceChartingDbContext>(provider =>
            provider.GetRequiredService<IDbContextFactory<PriceChartingDbContext>>().CreateDbContext());

        builder.Services.AddKeyedScoped(typeof(IRepository<>), Constants.RepositoryKey, typeof(PriceChartingRepository<>));

        return builder;
    }
}