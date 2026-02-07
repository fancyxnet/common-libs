using Quartz;

namespace Cracker.Scheduler;

public class SchedulerTaskConfiguration
{
    internal SchedulerTaskConfiguration(IServiceCollectionQuartzConfigurator serviceCollectionQuartzConfigurator)
    {
        ServiceCollectionQuartzConfigurator = serviceCollectionQuartzConfigurator;
    }

    public IServiceCollectionQuartzConfigurator ServiceCollectionQuartzConfigurator { get; }

    public void AddJob<T>(string cron, string? key = null, string group = "DEFAULT",
        Dictionary<string, object>? jobData = null, string? description = null) where T : JobBase
    {
        key ??= nameof(T);

        JobKey jobKey = new JobKey(key, group); ;
        TriggerKey triggerKey = new TriggerKey($"{key}_trigger", group);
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

    public void AddExeApiJob(string cron, string key, string method, string api, string group = "DEFAULT", string? body = null, string? description = null)
    {
        JobKey jobKey = new JobKey(key, group); ;
        TriggerKey triggerKey = new TriggerKey($"{key}_trigger", group);

        JobDataMap map = [];
        map.Put(JobDataKeyConstants.JOB_TYPE, JobDataKeyConstants.JOB_TYPE_VALUE);
        map.Put(JobDataKeyConstants.JOB_EXE_API, api);
        map.Put(JobDataKeyConstants.JOB_EXE_API_METHOD, method);
        map.Put(JobDataKeyConstants.JOB_EXE_API_BODY, body);

        ServiceCollectionQuartzConfigurator.AddJob<ExeApiJob>(o => o
            .WithIdentity(jobKey)
            .WithDescription(description));

        ServiceCollectionQuartzConfigurator.AddTrigger(o => o
            .ForJob(jobKey)
            .WithIdentity(triggerKey)
            .WithCronSchedule(cron)
            .UsingJobData(map));
    }
}
