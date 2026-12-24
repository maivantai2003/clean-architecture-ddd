using System.Security.Claims;
using Ai.Application.Abstractions.Security;

namespace Ai.WebAPI.Security;

public sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
    : ICurrentUser
{
    private ClaimsPrincipal User =>
        httpContextAccessor.HttpContext?.User
        ?? throw new InvalidOperationException("No active HTTP request.");

    public Guid UserId => ReadGuidClaim("sub");

    public Guid? TenantId
    {
        get
        {
            var value = User.FindFirstValue("tenant_id");
            return string.IsNullOrWhiteSpace(value)
                ? null
                : Guid.TryParse(value, out var tenantId)
                    ? tenantId
                    : throw new InvalidOperationException(
                        "The authenticated tenant claim is invalid.");
        }
    }

    private Guid ReadGuidClaim(string claimType)
    {
        var value = User.FindFirstValue(claimType);
        if (!Guid.TryParse(value, out var id) || id == Guid.Empty)
        {
            throw new InvalidOperationException(
                $"The authenticated {claimType} claim is missing or invalid.");
        }

        return id;
    }
}
