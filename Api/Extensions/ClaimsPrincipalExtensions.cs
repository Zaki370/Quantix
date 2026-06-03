using Domain.Enums;
using System.Security.Claims;

namespace Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    // Beispiel: user.GetUserId()
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.Parse(value!);
    }

    // Beispiel: user.HasPermission(Permission.UserCreate)
    public static bool HasPermission(this ClaimsPrincipal user, Permission permission)
    {
        return user.HasClaim("permission", permission.ToString());
    }
}