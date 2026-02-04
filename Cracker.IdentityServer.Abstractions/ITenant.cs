namespace Cracker.IdentityServer.Abstractions
{
    public interface ITenant
    {
        /// <summary>
        /// 租户ID
        /// </summary>
        string? TenantId { get; set; }
    }
}