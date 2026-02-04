using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Cracker.IdentityServer;

public class TokenManager
{
    private readonly IdentityServerOptions _options;
    public TokenManager(IOptionsMonitor<IdentityServerOptions> optionsMonitor)
    {
        _options = optionsMonitor.CurrentValue;
    }

    /// <summary>
    /// 生成Token
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="expireTime"></param>
    /// <returns></returns>
    public string GenerateToken(IEnumerable<Claim> claims, DateTime expireTime)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Jwt.IssuerSigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var securityToken = new JwtSecurityToken(
            issuer: _options.Jwt.ValidIssuer,
            audience: _options.Jwt.ValidAudience,
            claims: claims,
            expires: expireTime,
            signingCredentials: creds);

        var token = new JwtSecurityTokenHandler().WriteToken(securityToken);

        return token;
    }

    /// <summary>
    /// 从Token中获取用户身份
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public ClaimsPrincipal? GetPrincipalFromAccessToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();

        try
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Jwt.IssuerSigningKey));
            return handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateLifetime = false
            }, out SecurityToken validatedToken);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
