using Cracker.AssemblyScanner;
using Cracker.Scheduler.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Quartz;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Cracker.Scheduler;

public static class ApplicationBuilderExtensions
{
    readonly static Dictionary<string, Func<IDynamicJobManager, string, string, Task>> OperationJobMap = new Dictionary<string, Func<IDynamicJobManager, string, string, Task>>
    {
        ["PauseJob"] = (jobManager, name, group) => jobManager.PauseJobAsync(name, group),
        ["ResumeJob"] = (jobManager, name, group) => jobManager.ResumeJobAsync(name, group),
        ["DeleteJob"] = (jobManager, name, group) => jobManager.DeleteJobAsync(name, group),
    };

    public static void UseSchedulerDashboard(this IApplicationBuilder app)
    {
        app.Use(async (ctx, next) =>
        {
            try
            {
                var options = app.ApplicationServices.GetRequiredService<IOptionsMonitor<SchedulerOptions>>().CurrentValue;
                if (ctx.Request.Path.StartsWithSegments(options.PathBase))
                {
                    if (ctx.Request.Method == "POST")
                    {
                        var method = ctx.Request.Path.ToString().Replace(options.PathBase, "").Trim('/');
                        if (!options.ApiHasAccess(ctx, method))
                        {
                            ctx.Response.StatusCode = 403;
                            return;
                        }
                        var jobManager = app.ApplicationServices.GetRequiredService<IDynamicJobManager>();
                        var name = ctx.Request.Query["name"].ToString();
                        var group = ctx.Request.Query["group"].ToString();
                        switch (method)
                        {
                            case "AddJob":
                                var addJobReq = await ReadFromJsonAsync<AddJobRequest>(ctx);
                                if (addJobReq == null)
                                {
                                    ctx.Response.StatusCode = 400;
                                    return;
                                }
                                var (ok, err) = addJobReq.Validate();
                                if (!ok)
                                {
                                    ctx.Response.StatusCode = 400;
                                    await ctx.Response.WriteAsync(err);
                                    return;
                                }
                                var jobClassType = AssemblyManager.Instance.GetAssemblies().SelectMany(x => x.ExportedTypes).FirstOrDefault(s => s.IsClass && !s.IsAbstract && s.FullName == addJobReq.JobClassFullName);
                                if (jobClassType == null)
                                {
                                    ctx.Response.StatusCode = 200;
                                    await ctx.Response.WriteAsync($"{addJobReq.JobClassFullName}找不到");
                                    return;
                                }
                                if (!jobClassType.IsAssignableTo(typeof(IJob)))
                                {
                                    ctx.Response.StatusCode = 200;
                                    await ctx.Response.WriteAsync($"{addJobReq.JobClassFullName}需实现Cracker.Scheduler.JobBase接口");
                                    return;
                                }
                                await jobManager.AddJobAsync(jobClassType, addJobReq.JobName, addJobReq.JobGroup, addJobReq.CronExpression, addJobReq.JobData, addJobReq.Description);
                                await OkAsync(ctx);
                                return;
                            case "AddExeApiJob":
                                var addExeApiJobReq = await ReadFromJsonAsync<AddExeApiJobRequest>(ctx);
                                if (addExeApiJobReq == null)
                                {
                                    ctx.Response.StatusCode = 400;
                                    return;
                                }
                                var (ok3, err3) = addExeApiJobReq.Validate();
                                if (!ok3)
                                {
                                    ctx.Response.StatusCode = 400;
                                    await ctx.Response.WriteAsync(err3);
                                    return;
                                }
                                await jobManager.AddExeApiJob(addExeApiJobReq.JobName, addExeApiJobReq.JobGroup, addExeApiJobReq.CronExpression, addExeApiJobReq.Method, addExeApiJobReq.Api, addExeApiJobReq.Body, addExeApiJobReq.Description);
                                await OkAsync(ctx);
                                return;
                            case "UpdateJobSchedule":
                                var updateJobReq = await ReadFromJsonAsync<UpdateJobScheduleRequest>(ctx);
                                if (updateJobReq == null)
                                {
                                    ctx.Response.StatusCode = 400;
                                    return;
                                }
                                var (ok2, err2) = updateJobReq.Validate();
                                if (!ok2)
                                {
                                    ctx.Response.StatusCode = 400;
                                    await ctx.Response.WriteAsync(err2);
                                    return;
                                }
                                await jobManager.UpdateJobScheduleAsync(updateJobReq.TriggerName, updateJobReq.TriggerGroup, updateJobReq.NewCronExpression);
                                await OkAsync(ctx);
                                return;
                            case "JobList":
                                var jobList = await jobManager.GetAllJobsAsync();
                                ctx.Response.StatusCode = 200;
                                await ctx.Response.WriteAsync(JsonSerializer.Serialize(jobList));
                                return;
                            case "PauseJob":
                                await OperateJobAsync(ctx, jobManager, "PauseJob", name, group);
                                return;
                            case "ResumeJob":
                                await OperateJobAsync(ctx, jobManager, "ResumeJob", name, group);
                                return;
                            case "DeleteJob":
                                await OperateJobAsync(ctx, jobManager, "DeleteJob", name, group);
                                return;
                            case "TriggerJob":
                                var triggerJobMap = await ReadFromJsonAsync<Dictionary<string, object?>>(ctx);
                                await OperateJobAsync(ctx, jobManager, "TriggerJob", name, group, triggerJobMap);
                                return;
                            case "JobExists":
                                if (string.IsNullOrEmpty(name))
                                {
                                    ctx.Response.StatusCode = 400;
                                    return;
                                }
                                var exists = await jobManager.JobExistsAsync(name, group);
                                ctx.Response.StatusCode = 200;
                                await ctx.Response.WriteAsync(exists ? "1" : "0");
                                return;
                        }
                    }
                    else if (ctx.Request.Method == "GET" && ctx.Request.Path == options.PathBase)
                    {
                        await RenderDashboardAsync(ctx, options.PathBase);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ctx.Response.StatusCode = 500;
                await ctx.Response.WriteAsync(ex.Message);
                return;
            }
            await next();
        });
    }

    private async static Task OperateJobAsync(HttpContext ctx, IDynamicJobManager jobManager, string method, string name, string group, Dictionary<string, object?>? data = null)
    {
        if (string.IsNullOrEmpty(name))
        {
            ctx.Response.StatusCode = 400;
            return;
        }
        if (method == "TriggerJob")
        {
            await jobManager.TriggerJobAsync(name, group, data);
        }
        else
        {
            await OperationJobMap[method].Invoke(jobManager, name, group);
        }
        await OkAsync(ctx);
    }

    private async static Task OkAsync(HttpContext ctx)
    {
        ctx.Response.StatusCode = 200;
        await ctx.Response.WriteAsync("ok");
    }

    private async static Task<T?> ReadFromJsonAsync<T>(HttpContext ctx)
    {
        using var reader = new StreamReader(ctx.Request.Body);
        string body = await reader.ReadToEndAsync();
        return JsonSerializer.Deserialize<T>(body);
    }

    private async static Task RenderDashboardAsync(HttpContext ctx, string pathBase)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        string? name = assembly.GetManifestResourceNames().FirstOrDefault(x => x.EndsWith("index.html"));
        if (string.IsNullOrWhiteSpace(name)) return;

        using var stream = assembly.GetManifestResourceStream(name);
        if (stream == null)
        {
            throw new FileNotFoundException($"找不到内嵌资源: {name}");
        }

        using var reader = new StreamReader(stream, Encoding.UTF8);
        string html = reader.ReadToEnd().Replace("#{PATH_BASE}", pathBase);
        ctx.Response.StatusCode = 200;
        ctx.Response.ContentType = "text/html;charset=utf8";
        await ctx.Response.WriteAsync(html);
    }
}
