namespace Cracker.EventBus;

public class EventBusOptions
{
    public string RedisConnection { get; set; } = null!;
    public string TablePrefix { get; set; } = null!;
    public string DbConnection { get; set; } = null!;
    public string? DashboardPathBase { get; set; }
}
