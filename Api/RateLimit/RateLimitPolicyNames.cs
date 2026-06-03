namespace Api.RateLimit;

/// <summary>
/// Zentrale Policy-Namen für das Rate-Limiting.
/// Hier neue Namen eintragen wenn eine neue Policy hinzugefügt wird.
/// </summary>
public static class RateLimitPolicyNames
{
    /// <summary>Globales Limit – greift auf alle Requests</summary>
    public const string Global = "global";

    /// <summary>Login-Endpoint – schützt vor Brute-Force</summary>
    public const string Login = "login";

    /// <summary>MFA-Endpoints – schützt vor Code-Enumeration</summary>
    public const string Mfa = "mfa";

    /// <summary>Allgemeine API-Calls – stündliches Limit</summary>
    public const string Api = "api";
}
