using System.Text.Json.Serialization;

namespace Cracker.Scheduler.Models;

public class UpdateJobScheduleRequest
{
    [JsonPropertyName("triggerName")]
    public string TriggerName { get; set; } = null!;
    [JsonPropertyName("triggerGroup")]
    public string TriggerGroup { get; set; } = null!;
    [JsonPropertyName("newCronExpression")]
    public string NewCronExpression { get; set; } = null!;

    public (bool, string) Validate()
    {
        if (string.IsNullOrEmpty(TriggerName))
        {
            return (false, "TriggerName is required");
        }
        if (string.IsNullOrEmpty(TriggerName))
        {
            return (false, "TriggerGroup is required");
        }
        if (string.IsNullOrEmpty(NewCronExpression))
        {
            return (false, "NewCronExpression is required");
        }
        return (true, string.Empty);
    }
}
