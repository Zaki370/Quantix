namespace Api.Common.Responses;

public class ApiError
{
    public int StatusCode { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? Message { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
