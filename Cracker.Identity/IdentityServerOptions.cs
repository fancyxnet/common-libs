namespace Cracker.IdentityServer;

public class IdentityServerOptions
{
    public JwtOptions Jwt { get; set; } = null!;
}

public class JwtOptions
{
    public int ClockSkew { get; set; }
    public string ValidAudience { get; set; } = null!;
    public string ValidIssuer { get; set; } = null!;
    public string IssuerSigningKey { get; set; } = null!;
}