namespace Api.Common.Responses;

public class Meta
{
    public int? Page { get; set; }
    public int? PageSize { get; set; }
    public int? TotalCount { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
