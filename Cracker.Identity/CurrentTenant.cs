using Cracker.IdentityServer.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Cracker.IdentityServer
{
    public class CurrentTenant : ICurrentTenant
    {
        private readonly string? _tenantId;
        public string? TenantId => _tenantId;

        public CurrentTenant(string? id)
        {
            _tenantId = id;
        }

        public static ICurrentTenant Parse(HttpContext? context)
        {
            return context?.Features.Get<CurrentTenant>() ?? new CurrentTenant(null);
        }
    }
}