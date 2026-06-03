namespace Application.Dtos;

public class ApiError
{
    public int Status { get; set; }
    public int ErrorCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Details { get; set; }
}
