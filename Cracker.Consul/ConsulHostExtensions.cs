using Consul;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Cracker.Consul;

public static class ConsulHostExtensions
{
    public static void RegisterNode(this IHost host)
    {
        IServiceProvider serviceProvider = host.Services;

        var consulClient = serviceProvider.GetRequiredService<IConsulClient>();
        var hostApplicationLifetime = serviceProvider.GetRequiredService<IHostApplicationLifetime>();
        var nodeOptions = serviceProvider.GetRequiredService<IOptionsMonitor<ConsulNodeOptions>>().CurrentValue;

        var hostAddress = nodeOptions.Server;
        if (string.IsNullOrEmpty(hostAddress))
        {
            hostAddress = Environment.GetEnvironmentVariable(ConsulConstant.NodeServer);
            if (string.IsNullOrEmpty(hostAddress))
            {
                hostAddress = "localhost";
            }
        }
        var serverUrl = $"http://{hostAddress}:{nodeOptions.HttpPort}";
        var registration = new AgentServiceRegistration
        {
            ID = $"{nodeOptions.Name}-{hostAddress.Replace('.', '_')}-{nodeOptions.HttpPort}",
            Name = nodeOptions.Name,
            Address = hostAddress,
            Port = nodeOptions.HttpPort,
            Meta = new Dictionary<string, string>
            {
                { "HttpPort", nodeOptions.HttpPort.ToString() },
                { "GrpcPort", nodeOptions.GrpcPort.ToString() },
            },
            Check = new AgentServiceCheck
            {
                HTTP = new Uri(new Uri(serverUrl), ConsulConstant.ConsulHealthUrl).ToString(),
                Interval = TimeSpan.FromSeconds(30),
                Timeout = TimeSpan.FromSeconds(5),
                DeregisterCriticalServiceAfter = TimeSpan.FromSeconds(30),
                TLSSkipVerify = true
            }
        };

        hostApplicationLifetime.ApplicationStarted.Register(async () => await consulClient.Agent.ServiceRegister(registration));
        hostApplicationLifetime.ApplicationStopping.Register(async () => await consulClient.Agent.ServiceDeregister(registration.ID));
    }
}
