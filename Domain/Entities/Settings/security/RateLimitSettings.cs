namespace Domain.Entities.Settings.security;

public class RateLimitSettings
{
    public int requestsPerMinute { get; set; } = 60;
    public int loginRequestsPerMinute { get; set; } = 5;
    public int mfaRequestsPerMinute { get; set; } = 3;
    public int apiRequestsPerHour { get; set; } = 1000;
}
