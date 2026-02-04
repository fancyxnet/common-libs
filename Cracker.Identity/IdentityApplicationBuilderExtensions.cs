using Cracker.IdentityServer.Middlewares;
using Microsoft.AspNetCore.Builder;

namespace Cracker.IdentityServer;

public static class IdentityApplicationBuilderExtensions
{
    public static void UseCurrentUser(this IApplicationBuilder app)
    {
        app.UseMiddleware<CurrentUserMiddleware>();
    }

    public static void UseMultiTenancy(this IApplicationBuilder app)
    {
        app.UseMiddleware<MultiTenancyMiddleware>();
    }
}
