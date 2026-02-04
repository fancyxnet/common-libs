using Consul;
using Cracker.Consul.Discover;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Winton.Extensions.Configuration.Consul;

namespace Cracker.Consul;

public static class ConsulServiceCollectionExtensions
{
    public static IServiceCollection AddConsulDiscovery(this IServiceCollection services, ConsulDiscoveryOptions options)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.Address);
        ArgumentNullException.ThrowIfNull(options.Token);
        ArgumentNullException.ThrowIfNull(options.SetupNodeAction);

        services.AddOptions();
        services.AddMemoryCache();
        services.Configure<ConsulNodeOptions>(options.SetupNodeAction);

        services.AddSingleton<IConsulClient>(sp => new ConsulClient((cco) =>
        {
            cco.Address = new Uri(options.Address);
            cco.Token = options.Token;
        }));
        services.AddSingleton<ConsulHelper>();
        services.AddSingleton<ConsulDiscoverHttpHandler>();

        return services;
    }

    public static void AddConsulConfiguration(this ConfigurationManager configuration, string key, ConsulConfigurationOptions options)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(options.Address);
        ArgumentNullException.ThrowIfNull(options.Token);

        configuration.AddConsul(key, op =>
        {
            op.ConsulConfigurationOptions = (cco) =>
            {
                cco.Address = new Uri(options.Address);
                cco.Token = options.Token;
            };
            op.Optional = true;
            op.ReloadOnChange = true;
            op.OnLoadException = exceptionContext => { exceptionContext.Ignore = true; };
        });
    }
}
