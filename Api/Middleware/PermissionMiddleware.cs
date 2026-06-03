using Api.Extensions;
using Api.Security.Requirements;

namespace Api.Middleware;

public class PermissionMiddleware
{
    private readonly RequestDelegate _next;

    public PermissionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint != null)
        {
            var requirement = endpoint.Metadata.GetMetadata<IPermissionRequirement>();
            if (requirement != null)
            {
                var user = context.User;

                if (!user.Identity?.IsAuthenticated ?? false)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                if (!user.HasPermission(requirement.Permission))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }
            }
        }

        await _next(context);
    }
}
