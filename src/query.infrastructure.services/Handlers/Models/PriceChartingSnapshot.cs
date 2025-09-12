namespace integration_services.Handlers.Models;

public class PriceChartingSnapshot
{
    public int Id { get; set; }
    public int PriceChartingId { get; set; }
    public string Name { get; set; } = null!;
    public string ConsoleName { get; set; } = null!;
    public decimal? CompleteInBoxPrice { get; set; }
    public decimal? LoosePrice { get; set; }
    public decimal? NewPrice { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}