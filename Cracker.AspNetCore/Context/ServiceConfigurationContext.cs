using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cracker.AspNetCore.Context;

public class ServiceConfigurationContext
{
    internal ServiceConfigurationContext(IServiceCollection services, ConfigurationManager configuration)
    {
        Services = services;
        Configuration = configuration;
    }

    public IServiceCollection Services { get; }
    public ConfigurationManager Configuration { get; }
}