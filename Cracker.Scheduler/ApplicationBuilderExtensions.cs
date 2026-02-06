using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Cracker.Scheduler;

public static class ApplicationBuilderExtensions
{
    public static void UseSchedulerDashboard(this IApplicationBuilder app)
    {
        app.Use(async (ctx, next) =>
        {
            var options = app.ApplicationServices.GetRequiredService<IOptionsMonitor<SchedulerOptions>>().CurrentValue;
            if (ctx.Request.Path.StartsWithSegments(options.PathBase))
            {
                if (ctx.Request.Method == "POST")
                {
                    var jobManager = app.ApplicationServices.GetRequiredService<IDynamicJobManager>();
                    switch (ctx.Request.Path.ToString().Replace(options.PathBase, ""))
                    {
                        case "Login":
                            break;
                        case "AddJob":
                            JsonSerializer.Deserialize<JobInfo>(ctx.Request.Body);
                            break;
                    }
                }
            }
            await next();
        });
    }
}
