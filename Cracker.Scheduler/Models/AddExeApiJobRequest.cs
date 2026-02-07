using System.Text.Json.Serialization;

namespace Cracker.Scheduler.Models;

public class AddExeApiJobRequest
{
    [JsonPropertyName("jobName")]
    public string JobName { get; set; } = null!;
    [JsonPropertyName("jobGroup")]
    public string JobGroup { get; set; } = "DEFAULT";
    [JsonPropertyName("cronExpression")]
    public string CronExpression { get; set; } = null!;
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    [JsonPropertyName("method")]
    public string Method { get; set; } = null!;
    [JsonPropertyName("api")]
    public string Api { get; set; } = null!;
    [JsonPropertyName("body")]
    public string? Body { get; set; }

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
        if (string.IsNullOrEmpty(Method))
        {
            return (false, "Method is required");
        }
        if (string.IsNullOrEmpty(Api))
        {
            return (false, "Api is required");
        }
        return (true, string.Empty);
    }
}
