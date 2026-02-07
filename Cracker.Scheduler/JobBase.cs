using Quartz;

namespace Cracker.Scheduler;

public abstract class JobBase : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var ctx = new JobRunningContext(context);
        await Invoke(ctx);
    }

    public abstract Task Invoke(JobRunningContext context);
}

public class JobRunningContext
{
    private readonly IJobExecutionContext _ctx;

    public JobRunningContext(IJobExecutionContext ctx)
    {
        _ctx = ctx;
    }

    public object? Get(string key)
    {
        return _ctx.Get(key);
    }

    public object? GetFromJobDataMap(string key)
    {
        return _ctx.MergedJobDataMap.TryGetValue(key, out object? value) ? value : null;
    }
}

internal class JobDataKeyConstants
{
    public const string JOB_TYPE = "CRACKER_SCHEDULER_JOB_TYPE";
    public const string JOB_TYPE_VALUE = "API";
    public const string JOB_EXE_API = "CRACKER_SCHEDULER_JOB_EXE_API";
    public const string JOB_EXE_API_METHOD = "CRACKER_SCHEDULER_JOB_EXE_API_METHOD";
    public const string JOB_EXE_API_BODY = "CRACKER_SCHEDULER_JOB_EXE_API_BODY";
}