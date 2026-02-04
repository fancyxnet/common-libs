namespace Cracker.Consul;

public class ConsulDiscoveryOptions : ConsulConfigurationOptions
{
    public Action<ConsulNodeOptions> SetupNodeAction { get; set; } = null!;
}
