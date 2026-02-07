using Cracker.Scheduler.Models;

namespace Cracker.Scheduler;

public interface IDynamicJobManager
{
    Task AddJobAsync<TJob>(string jobName, string jobGroup, string cronExpression,
        Dictionary<string, object>? jobData = null, string? description = null) where TJob : JobBase;
    Task AddJobAsync(Type jobType, string jobName, string jobGroup, string cronExpression,
        Dictionary<string, object>? jobData = null, string? description = null);
    Task AddExeApiJob(string jobName, string jobGroup, string cronExpression, string method, string api,
        string? body = null, string? description = null);
    Task UpdateJobScheduleAsync(string triggerName, string triggerGroup, string newCronExpression);
    Task PauseJobAsync(string jobName, string jobGroup);
    Task ResumeJobAsync(string jobName, string jobGroup);
    Task DeleteJobAsync(string jobName, string jobGroup);
    Task TriggerJobAsync(string jobName, string jobGroup, Dictionary<string, object?>? data = null);
    Task<List<JobInfo>> GetAllJobsAsync();
    Task<bool> JobExistsAsync(string jobName, string jobGroup);
}
