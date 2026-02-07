using Microsoft.AspNetCore.Http;

namespace Cracker.Scheduler;

public class SchedulerOptions
{
    public string ConnectionString { get; set; } = null!;
    public string SchedulerId { get; set; } = "AUTO";
    public bool AutoCreatedTable { get; set; }
    public Action<SchedulerTaskConfiguration>? Configure { get; set; }
    public string PathBase { get; set; } = "/CrackerScheduler";
    public Func<HttpContext, string, bool> ApiHasAccess { get; set; } = (p, m) => true;
}