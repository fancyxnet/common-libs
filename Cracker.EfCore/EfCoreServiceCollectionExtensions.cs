using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Cracker.EfCore;

public static class EfCoreServiceCollectionExtensions
{
    public static void AddEfCore<TDbContext>(this IServiceCollection services, Action<EfCoreOptions> setupAction) where TDbContext : EfCoreDbContextBase
    {
        ArgumentNullException.ThrowIfNull(services);

        EfCoreOptions options = new();
        setupAction(options);
        ArgumentNullException.ThrowIfNull(options.ConnectionString);
        services.Configure<EfCoreOptions>(setupAction);

        var connectionString = options.ConnectionString;
        services.AddDbContext<DbContext, TDbContext>(opt
            =>
        {
            var c = opt.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            if (options.UseSnakeCaseNaming)
            {
                c.UseSnakeCaseNamingConvention();
            }
            opt.LogTo(Console.WriteLine, LogLevel.Information)
#if DEBUG
                   .EnableSensitiveDataLogging()
#endif
                   .EnableDetailedErrors();
        });
        services.TryAddScoped<IUnitOfWorkManager, UnitOfWorkManager>();
        services.TryAddScoped(typeof(IRepository<>), typeof(BaseRepository<>));

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
    }
}