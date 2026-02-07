using Cracker.AspNetCore.AutoInject;
using Cracker.AspNetCore.Context;
using Cracker.EfCore;
using Cracker.Scheduler;

namespace A.Demo
{
    public class DemoModule : ModuleBase
    {
        public override void Configure(ApplicationInitializationContext context)
        {
            context.Application.UseSchedulerDashboard();
        }

        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var connectionString = context.Configuration.GetConnectionString("Default")!;
            context.Services.AddEfCore<DemoDbContext>(options =>
            {
                options.ConnectionString = connectionString;
            });
            context.Services.AddScheduler(options =>
            {
                options.ConnectionString = connectionString;
                options.AutoCreatedTable = false;
                options.Configure = o =>
                {
                    //o.AddJob<TestJob>("0/5 * * * * ?");
                    //o.AddExeApiJob("0/5 * * * * ?", "test1", "GET", "https://www.baidu.com");
                    //o.AddExeApiJob("0/5 * * * * ?", "test2", "GET", "https://www.baidu.com");
                };
            });
        }
    }
}
