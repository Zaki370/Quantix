# Rate Limiting – How It Works & How to Extend

## Architektur

```
Request
  └─► RateLimitMiddleware              (Api/RateLimit/RateLimitMiddleware.cs)
          └─► RateLimitSettingsLoader  (liest via IAppSettingsRepositoryQuery)
                  └─► IMemoryCacheService  (Cache: 5 Min TTL, Key: "ratelimit_settings")
                          └─► security.RateLimitSettings (aus DB / SeedData)
```

## Konfigurierte Policies

| Policy  | Trifft auf...                    | Fenster | Quelle (RateLimitSettings)   |
|---------|----------------------------------|---------|------------------------------|
| global  | alle anderen Pfade               | 1 Min   | `requestsPerMinute`          |
| login   | `/auth/login`, `/auth/setup`     | 1 Min   | `loginRequestsPerMinute`     |
| mfa     | `/auth/mfa`, `/auth/verify`      | 1 Min   | `mfaRequestsPerMinute`       |
| api     | `/api/**`                        | 1 Std   | `apiRequestsPerHour`         |

## Settings ändern (ohne Code-Änderung)

Die Werte stehen in `Domain/Entities/Settings/security/RateLimitSettings.cs` als Defaults
und werden nach 5 Minuten aus dem Cache neu geladen.

Über das Admin-API kann `security` in den AppSettings aktualisiert werden – die Middleware
übernimmt die neuen Werte automatisch nach Ablauf der Cache-TTL.

## Neue Policy hinzufügen

### 1. Namen registrieren
```csharp
// Api/RateLimit/RateLimitPolicyNames.cs
public const string Checkout = "checkout";
```

### 2. Wert in RateLimitSettings ergänzen
```csharp
// Domain/Entities/Settings/security/RateLimitSettings.cs
public int checkoutRequestsPerMinute { get; set; } = 10;
```

### 3. Policy in der Middleware verdrahten
```csharp
// RateLimitMiddleware.cs → ResolvePolicy()
if (path.Contains("/checkout"))
    return (RateLimitPolicyNames.Checkout, s.checkoutRequestsPerMinute, TimeSpan.FromMinutes(1));
```

Das war es – kein Neustart nötig (außer für Settings-Änderungen während laufendem Cache).

## Response bei Limit-Überschreitung

```
HTTP 429 Too Many Requests
Retry-After: 42
X-RateLimit-Policy: login

{
  "status": 429,
  "message": "Too many requests. Retry after 42s.",
  "policy": "login"
}
```

## Logging

Jede Überschreitung wird als **Warning** geloggt:
```
Rate limit exceeded | Policy=login | IP=1.2.3.4 | Path=/api/v2/auth/login | Limit=5/60s
```
