namespace Cracker.Consul;

public class ConsulNodeOptions
{
    public string Name { get; set; } = null!;
    public string Server { get; set; } = null!;
    public int HttpPort { get; set; }
    public int GrpcPort { get; set; }
}
