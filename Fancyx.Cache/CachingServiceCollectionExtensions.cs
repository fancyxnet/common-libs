using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Cracker.Caching;

public static class CachingServiceCollectionExtensions
{
    public static IServiceCollection AddCacheClient(this IServiceCollection services, Action<CacheClientOptions>? setupAction = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        CacheClientOptions cachingOptions = new();
        if (setupAction != null)
        {
            setupAction(cachingOptions);
            services.Configure(setupAction);
        }

        services.AddOptions();
        services.TryAddScoped<ICacheClient>(sp =>
        {
            string prefix = cachingOptions.GetCachingPrefix?.Invoke(sp) ?? "";
            return new CacheClient(prefix);
        });

        return services;
    }
}
