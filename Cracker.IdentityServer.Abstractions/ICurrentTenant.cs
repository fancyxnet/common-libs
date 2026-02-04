namespace Cracker.IdentityServer.Abstractions
{
    public interface ICurrentTenant
    {
        string? TenantId { get; }
    }
}