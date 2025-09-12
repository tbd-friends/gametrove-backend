using pricecharting.infrastructure.Contexts;
using shared_kernel.Contracts;

namespace pricecharting.infrastructure;

public class PriceChartingRepository<TEntity>(PriceChartingDbContext context) :
    Repository<TEntity>(context)
    where TEntity : class;