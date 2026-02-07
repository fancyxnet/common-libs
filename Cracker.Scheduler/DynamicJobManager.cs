using Cracker.Scheduler.Models;
using Quartz;
using Quartz.Impl.Matchers;

namespace Cracker.Scheduler;

internal class DynamicJobManager : IDynamicJobManager
{
    private readonly ISchedulerFactory _schedulerFactory;

    public DynamicJobManager(ISchedulerFactory schedulerFactory)
    {
        _schedulerFactory = schedulerFactory;
    }

    private Task<IScheduler> GetSchedulerAsync()
    {
        return _schedulerFactory.GetScheduler();
    }

    public async Task AddJobAsync<TJob>(string jobName, string jobGroup, string cronExpression,
        Dictionary<string, object>? jobData = null, string? description = null) where TJob : JobBase
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);

        // 检查作业是否已存在
        if (await scheduler.CheckExists(jobKey))
        {
            throw new InvalidOperationException($"Job '{jobName}' in group '{jobGroup}' already exists");
        }

        // 创建作业
        JobDataMap map = [];
        if (jobData != null)
        {
            map.PutAll(jobData);
            map.ClearDirtyFlag();
        }
        var job = JobBuilder.Create<TJob>()
            .WithIdentity(jobKey)
            .StoreDurably()
            .WithDescription(description)
            .UsingJobData(map)
            .Build();

        // 创建触发器
        var trigger = TriggerBuilder.Create()
            .WithIdentity($"{jobName}_trigger", jobGroup)
            .WithCronSchedule(cronExpression, x => x
                .InTimeZone(TimeZoneInfo.Local))
            .ForJob(jobKey)
            .Build();

        await scheduler.ScheduleJob(job, trigger);
    }

    public async Task AddJobAsync(Type jobType, string jobName, string jobGroup, string cronExpression,
    Dictionary<string, object>? jobData = null, string? description = null)
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);

        // 检查作业是否已存在
        if (await scheduler.CheckExists(jobKey))
        {
            throw new InvalidOperationException($"Job '{jobName}' in group '{jobGroup}' already exists");
        }

        // 创建作业
        JobDataMap map = [];
        if (jobData != null)
        {
            map.PutAll(jobData);
            map.ClearDirtyFlag();
        }
        var job = JobBuilder.Create(jobType)
            .WithIdentity(jobKey)
            .StoreDurably()
            .WithDescription(description)
            .UsingJobData(map)
            .Build();

        // 创建触发器
        var trigger = TriggerBuilder.Create()
            .WithIdentity($"{jobName}_trigger", jobGroup)
            .WithCronSchedule(cronExpression, x => x
                .InTimeZone(TimeZoneInfo.Local))
            .ForJob(jobKey)
            .Build();

        await scheduler.ScheduleJob(job, trigger);
    }

    public async Task UpdateJobScheduleAsync(string triggerName, string triggerGroup, string newCronExpression)
    {
        var scheduler = await GetSchedulerAsync();
        var triggerKey = new TriggerKey(triggerName, triggerGroup);

        if (!await scheduler.CheckExists(triggerKey))
        {
            throw new InvalidOperationException($"Trigger '{triggerName}' in group '{triggerGroup}' does not exist");
        }

        var oldTrigger = await scheduler.GetTrigger(triggerKey);
        var jobKey = oldTrigger!.JobKey;

        var newTrigger = TriggerBuilder.Create()
            .WithIdentity(triggerKey)
            .WithCronSchedule(newCronExpression, x => x
                .InTimeZone(TimeZoneInfo.Local))
            .ForJob(jobKey)
            .Build();

        await scheduler.RescheduleJob(triggerKey, newTrigger);
    }

    public async Task PauseJobAsync(string jobName, string jobGroup)
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);

        if (await scheduler.CheckExists(jobKey))
        {
            await scheduler.PauseJob(jobKey);
        }
    }

    public async Task ResumeJobAsync(string jobName, string jobGroup)
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);

        if (await scheduler.CheckExists(jobKey))
        {
            await scheduler.ResumeJob(jobKey);
        }
    }

    public async Task DeleteJobAsync(string jobName, string jobGroup)
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);

        if (await scheduler.CheckExists(jobKey))
        {
            await scheduler.DeleteJob(jobKey);
        }
    }

    public async Task TriggerJobAsync(string jobName, string jobGroup, Dictionary<string, object?>? data = null)
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);

        if (await scheduler.CheckExists(jobKey))
        {
            JobDataMap map = [];
            if (data != null)
            {
                foreach (var item in data)
                {
                    map.Add(item.Key, item.Value);
                }
            }
            await scheduler.TriggerJob(jobKey, map);
        }
    }

    public async Task<List<JobInfo>> GetAllJobsAsync()
    {
        var scheduler = await GetSchedulerAsync();
        var jobs = new List<JobInfo>();
        var jobGroups = await scheduler.GetJobGroupNames();

        foreach (var group in jobGroups)
        {
            var groupMatcher = GroupMatcher<JobKey>.GroupEquals(group);
            var jobKeys = await scheduler.GetJobKeys(groupMatcher);

            foreach (var jobKey in jobKeys)
            {
                var detail = await scheduler.GetJobDetail(jobKey);
                var triggers = await scheduler.GetTriggersOfJob(jobKey);

                foreach (var trigger in triggers)
                {
                    var state = await scheduler.GetTriggerState(trigger.Key);
                    var nextFireTime = trigger.GetNextFireTimeUtc();
                    string? cronExpression = string.Empty;

                    if (trigger is ICronTrigger cronTrigger)
                    {
                        cronExpression = cronTrigger.CronExpressionString;
                    }

                    // 获取 JobDataMap
                    var jobDataMap = detail?.JobDataMap ?? trigger.JobDataMap;
                    var jobData = new Dictionary<string, object?>();
                    foreach (var key in jobDataMap.Keys)
                    {
                        jobData[key] = jobDataMap[key];
                    }

                    jobs.Add(new JobInfo
                    {
                        JobName = jobKey.Name,
                        JobGroup = jobKey.Group,
                        TriggerName = trigger.Key.Name,
                        TriggerGroup = trigger.Key.Group,
                        JobType = detail!.JobType.Name,
                        State = state.ToString(),
                        NextFireTime = nextFireTime?.LocalDateTime,
                        Description = detail.Description,
                        LastFireTime = trigger.GetPreviousFireTimeUtc()?.LocalDateTime,
                        CronExpression = cronExpression,
                        JobData = jobData
                    });
                }
            }
        }

        return jobs;
    }

    public async Task<bool> JobExistsAsync(string jobName, string jobGroup)
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);
        return await scheduler.CheckExists(jobKey);
    }

    public async Task AddExeApiJob(string jobName, string jobGroup, string cronExpression, string method, string api, string? body = null, string? description = null)
    {
        var scheduler = await GetSchedulerAsync();
        var jobKey = new JobKey(jobName, jobGroup);

        // 检查作业是否已存在
        if (await scheduler.CheckExists(jobKey))
        {
            throw new InvalidOperationException($"Job '{jobName}' in group '{jobGroup}' already exists");
        }

        JobDataMap map = [];
        map.Put(JobDataKeyConstants.JOB_TYPE, JobDataKeyConstants.JOB_TYPE_VALUE);
        map.Put(JobDataKeyConstants.JOB_EXE_API, api);
        map.Put(JobDataKeyConstants.JOB_EXE_API_METHOD, method);
        map.Put(JobDataKeyConstants.JOB_EXE_API_BODY, body);

        // 创建作业
        var job = JobBuilder.Create<ExeApiJob>()
            .WithIdentity(jobKey)
            .StoreDurably()
            .WithDescription(description)
            .UsingJobData(map)
            .Build();

        // 创建触发器
        var trigger = TriggerBuilder.Create()
            .WithIdentity($"{jobName}_trigger", jobGroup)
            .WithCronSchedule(cronExpression, x => x
                .InTimeZone(TimeZoneInfo.Local))
            .ForJob(jobKey)
            .Build();

        await scheduler.ScheduleJob(job, trigger);
    }
}
