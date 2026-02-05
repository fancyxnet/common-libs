using Cracker.AssemblyScanner;
using DotNetCore.CAP;
using Microsoft.Extensions.DependencyInjection;

using StackExchange.Redis;

using System.Reflection;

namespace Cracker.EventBus;

public static class EventBusServiceCollectionExtensions
{
    public static IServiceCollection AddEventBus(this IServiceCollection services, EventBusOptions options)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddCap(x =>
        {
            x.UseRedis(opt =>
            {
                opt.Configuration = ConfigurationOptions.Parse(options.RedisConnection);
            });
            x.UseMySql(opt =>
            {
                opt.TableNamePrefix = options.TablePrefix;
                opt.ConnectionString = options.DbConnection;
            });
#if DEBUG
            x.UseDashboard(opt =>
            {
                opt.PathBase = options.DashboardPathBase ?? "/CAP";
            });
#endif
        });

        //自动以Scoped方式注册ICapSubscribe实现类
        var baseType = typeof(ICapSubscribe);
        foreach (var assembly in AssemblyManager.Instance.GetAssemblies())
        {
            IEnumerable<TypeInfo> types = assembly.DefinedTypes.Where(x => !x.IsAbstract && x.IsClass && !x.IsSealed && x != baseType && x.IsAssignableTo(baseType));
            foreach (var type in types)
            {
                services.AddScoped(type);
            }
        }

        return services;
    }
}