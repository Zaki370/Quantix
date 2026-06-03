namespace Application.Common.Models;

public class QueryParams
{
    public string? FilterBy { get; set; }
    public string? Filter { get; set; }
    public string? SortBy { get; set; }
    public string? SortDir { get; set; } = "asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
