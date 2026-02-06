using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Quartz;
using Quartz.AspNetCore;

namespace Cracker.Scheduler;

public static class SchedulerServiceCollectionExtensions
{
    public static IServiceCollection AddScheduler(this IServiceCollection services, Action<SchedulerOptions> setupAction)
    {
        ArgumentNullException.ThrowIfNull(services);

        SchedulerOptions options = new();
        setupAction(options);
        ArgumentNullException.ThrowIfNull(options.ConnectionString);

        if (options.AutoCreatedTable) SqlInitializer.ExecuteInitSql(options.ConnectionString);

        services.AddOptions();
        services.Configure<SchedulerOptions>(setupAction);
        services.AddQuartz(q =>
        {
            q.SchedulerId = options.SchedulerId;
            q.UsePersistentStore(store =>
            {
                store.UseProperties = false;
                store.UseSystemTextJsonSerializer();
                store.UseMySql(options.ConnectionString);
                store.UseClustering(c =>
                {
                    c.CheckinInterval = TimeSpan.FromSeconds(15);
                    c.CheckinMisfireThreshold = TimeSpan.FromSeconds(30);
                });
            });

            var conf = new SchedulerTaskConfiguration(q);
            options.Configure?.Invoke(conf);
        });

        services.AddQuartzServer(options =>
        {
            options.WaitForJobsToComplete = true;
        });

        services.TryAddSingleton<IDynamicJobManager, DynamicJobManager>();

        return services;
    }
}
