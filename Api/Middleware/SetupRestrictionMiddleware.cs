namespace Api.Middleware;

public class SetupRestrictionMiddleware
{
    private readonly RequestDelegate _next;

    public SetupRestrictionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var user = context.User;

        if (user.Identity?.IsAuthenticated == true)
        {
            var setupRequired = user.Claims.Any(c => c.Type == "setup-required" && c.Value == "true");
            var path = context.Request.Path.Value?.ToLower() ?? "";

            // API-Version entfernen (egal ob v1, v2, v99)
            if (path.StartsWith("/api/"))
            {
                var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

                // segments[0] = "api"
                // segments[1] = "v1" oder "v2" oder "v123"
                if (segments.Length >= 2)
                {
                    path = "/" + string.Join("/", segments.Skip(2));
                }
            }

            var isSetupRoute = path.StartsWith("/admin/setup");
            var isMfaRoute = path.StartsWith("/auth/mfa");

            if (setupRequired && !(isSetupRoute || isMfaRoute))
            {
                context.Response.StatusCode = 403;
                return;
            }
        }

        await _next(context);
    }

}
