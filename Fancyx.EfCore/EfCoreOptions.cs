namespace Cracker.EfCore;

public class EfCoreOptions
{
    public string ConnectionString { get; set; } = null!;
    public bool EnabledMultiTenancy { get; set; } = false;
}
