namespace integration_services.Infrastructure;

public class MonitoringOptions
{
    public required IEnumerable<string> Tables { get; set; }
}