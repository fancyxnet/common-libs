using System.Security.Claims;

namespace Cracker.IdentityServer.Abstractions
{
    public interface ICurrentUser
    {
        long? Id { get; }

        string? UserName { get; }

        Claim FindClaim(string type);

        IEnumerable<Claim> GetClaims();

        bool IsInRoles(params string[] roles);
    }
}