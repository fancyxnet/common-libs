using Cracker.IdentityServer.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Cracker.IdentityServer;

public static class IdentityServerServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityServer(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddHttpContextAccessor();

        services.TryAddScoped<ICurrentUser>(sp => CurrentUser.Parse(sp.GetRequiredService<IHttpContextAccessor>().HttpContext));
        services.TryAddScoped<ICurrentTenant>(sp => CurrentTenant.Parse(sp.GetRequiredService<IHttpContextAccessor>().HttpContext));

        return services;
    }
}
