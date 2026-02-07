using System.Text.Json.Serialization;

namespace Cracker.Scheduler.Models;

public class AddJobRequest
{
    [JsonPropertyName("jobName")]
    public string JobName { get; set; } = null!;
    [JsonPropertyName("jobGroup")]
    public string JobGroup { get; set; } = "DEFAULT";
    [JsonPropertyName("cronExpression")]
    public string CronExpression { get; set; } = null!;
    [JsonPropertyName("jobData")]
    public Dictionary<string, object>? JobData { get; set; }
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    [JsonPropertyName("jobClassFullName")]
    public string JobClassFullName { get; set; } = null!;

    public (bool, string) Validate()
    {
        if (string.IsNullOrEmpty(JobName))
        {
            return (false, "JobName is required");
        }
        if (string.IsNullOrEmpty(JobGroup))
        {
            return (false, "JobGroup is required");
        }
        if (string.IsNullOrEmpty(CronExpression))
        {
            return (false, "CronExpression is required");
        }
        if (string.IsNullOrEmpty(JobClassFullName))
        {
            return (false, "JobClassFullName is required");
        }
        return (true, string.Empty);
    }
}
