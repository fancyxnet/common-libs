namespace Cracker.Scheduler.Models;

public class JobInfo
{
    public string JobName { get; set; } = null!;
    public string? JobGroup { get; set; } 
    public string TriggerName { get; set; } = null!;
    public string? TriggerGroup { get; set; }
    public string JobType { get; set; } = null!;
    public string State { get; set; } = null!;
    public DateTime? NextFireTime { get; set; }
    public DateTime? LastFireTime { get; set; }
    public string? Description { get; set; }
    public string? CronExpression { get; set; }
    public Dictionary<string, object?>? JobData { get; set; }
}
