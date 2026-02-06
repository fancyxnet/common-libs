using Quartz;

namespace Cracker.Scheduler;

public class SchedulerTaskConfiguration
{
    internal SchedulerTaskConfiguration(IServiceCollectionQuartzConfigurator serviceCollectionQuartzConfigurator)
    {
        ServiceCollectionQuartzConfigurator = serviceCollectionQuartzConfigurator;
    }

    public IServiceCollectionQuartzConfigurator ServiceCollectionQuartzConfigurator { get; }

    public void AddJob<T>(string cron, string? key = null, string? group = null,
        Dictionary<string, object>? jobData = null, string? description = null) where T : IJob
    {
        key ??= nameof(T);

        JobKey jobKey;
        TriggerKey triggerKey;
        if (!string.IsNullOrWhiteSpace(group))
        {
            jobKey = new JobKey(key, group);
            triggerKey = new TriggerKey($"{key}_trigger", group);
        }
        else
        {
            jobKey = new JobKey(key);
            triggerKey = new TriggerKey($"{key}_trigger");
        }
        JobDataMap map = [];
        if (jobData != null)
        {
            map.PutAll(jobData);
            map.ClearDirtyFlag();
        }
        ServiceCollectionQuartzConfigurator.AddJob<T>(o => o
            .WithIdentity(jobKey)
            .WithDescription(description));

        ServiceCollectionQuartzConfigurator.AddTrigger(o => o
            .ForJob(jobKey)
            .WithIdentity(triggerKey)
            .WithCronSchedule(cron)
            .UsingJobData(map));
    }
}
