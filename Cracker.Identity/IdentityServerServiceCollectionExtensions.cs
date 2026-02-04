using Cracker.IdentityServer.Abstractions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Cracker.IdentityServer;

public static class IdentityServerServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityServer(this IServiceCollection services, Action<IdentityServerOptions> setupAction)
    {
        ArgumentNullException.ThrowIfNull(services);

        IdentityServerOptions options = new();
        setupAction(options);
        services.Configure<IdentityServerOptions>(setupAction);

        services.AddOptions();
        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        services.TryAddScoped<ICurrentUser>(sp => CurrentUser.Parse(sp.GetRequiredService<IHttpContextAccessor>().HttpContext));
        services.TryAddScoped<ICurrentTenant>(sp => CurrentTenant.Parse(sp.GetRequiredService<IHttpContextAccessor>().HttpContext));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(Convert.ToInt32(options.Jwt.ClockSkew)),
                    ValidateIssuerSigningKey = true,
                    ValidAudience = options.Jwt.ValidAudience,
                    ValidIssuer = options.Jwt.ValidIssuer,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Jwt.IssuerSigningKey))
                };
            });
        services.AddSingleton<TokenManager>();

        return services;
    }
}
