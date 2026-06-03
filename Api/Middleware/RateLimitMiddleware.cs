using Api.RateLimit;
using System.Collections.Concurrent;
using System.Net;

namespace Api.Middleware;

/// <summary>
/// Rate-Limiting Middleware mit Sliding-Window-Logik per IP.
/// 
/// Wie es funktioniert:
///  - Jeder Request wird gegen ein Fenster geprüft (z.B. 60 Requests / Minute)
///  - Der Key ist: PolicyName + IP-Adresse
///  - Bei Überschreitung: 429 Too Many Requests + Retry-After Header
/// 
/// Wie man eine neue Policy hinzufügt:
///  1. Neuen Namen in RateLimitPolicyNames eintragen
///  2. Neues Window in _windows im Konstruktor registrieren
///  3. Policy auf dem gewünschten Endpoint mit [RateLimit("name")] oder direkt
///     in der Middleware-Routing-Logik verdrahten
/// </summary>
public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitMiddleware> _logger;

    // Stores: Key = "policyName:ip" → Queue von Request-Timestamps
    private static readonly ConcurrentDictionary<string, Queue<DateTime>> _windows = new();
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public RateLimitMiddleware(RequestDelegate next, ILogger<RateLimitMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var loader = context.RequestServices.GetRequiredService<RateLimitSettingsLoader>();
        var settings = await loader.LoadAsync(context.RequestAborted);

        var ip = GetClientIp(context);
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

        // Policy und Fenster anhand des Pfads bestimmen
        var (policyName, maxRequests, window) = ResolvePolicy(path, settings);

        var key = $"{policyName}:{ip}";
        var now = DateTime.UtcNow;

        await _lock.WaitAsync();
        try
        {
            var queue = _windows.GetOrAdd(key, _ => new Queue<DateTime>());

            // Alte Einträge außerhalb des Fensters entfernen
            while (queue.Count > 0 && (now - queue.Peek()) > window)
                queue.Dequeue();

            if (queue.Count >= maxRequests)
            {
                // Retry-After: Sekunden bis das älteste Element abläuft
                var retryAfter = (int)(window - (now - queue.Peek())).TotalSeconds + 1;

                _logger.LogWarning(
                    "Rate limit exceeded | Policy={Policy} | IP={Ip} | Path={Path} | Limit={Limit}/{Window}s",
                    policyName, ip, path, maxRequests, window.TotalSeconds);

                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.Headers["Retry-After"] = retryAfter.ToString();
                context.Response.Headers["X-RateLimit-Policy"] = policyName;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(
                    $"{{\"status\":429,\"message\":\"Too many requests. Retry after {retryAfter}s.\",\"policy\":\"{policyName}\"}}");
                return;
            }

            queue.Enqueue(now);
        }
        finally
        {
            _lock.Release();
        }

        await _next(context);
    }

    /// <summary>
    /// Ordnet einen Pfad der passenden Rate-Limit-Policy zu.
    /// Neue Endpoints → hier einen weiteren case eintragen.
    /// </summary>
    private static (string policy, int maxRequests, TimeSpan window) ResolvePolicy(
        string path,
        Domain.Entities.Settings.security.RateLimitSettings s)
    {
        // Login-Endpunkte
        if (path.Contains("/auth/login") || path.Contains("/auth/setup"))
            return (RateLimitPolicyNames.Login, s.loginRequestsPerMinute, TimeSpan.FromMinutes(1));

        // MFA-Endpunkte
        if (path.Contains("/auth/mfa") || path.Contains("/auth/verify"))
            return (RateLimitPolicyNames.Mfa, s.mfaRequestsPerMinute, TimeSpan.FromMinutes(1));

        // API-Endpunkte (stündlich)
        if (path.StartsWith("/api/"))
            return (RateLimitPolicyNames.Api, s.apiRequestsPerHour, TimeSpan.FromHours(1));

        // Global (alles andere)
        return (RateLimitPolicyNames.Global, s.requestsPerMinute, TimeSpan.FromMinutes(1));
    }

    private static string GetClientIp(HttpContext context)
    {
        // X-Forwarded-For berücksichtigen (Proxy/Load-Balancer)
        var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwarded))
            return forwarded.Split(',')[0].Trim();

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
