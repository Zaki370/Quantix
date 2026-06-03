using Application.Dtos;
using MediatR;

namespace Application.Features.Auth.Queries.GetUsersList;

public class GetUsersListQuery : IRequest<PaginatedResult<UserListDto>>
{
    // Filter
    public string? Search { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }

    // Pagination
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    // Sorting
    public string? SortBy { get; set; } = "createdAt";
    public string? SortOrder { get; set; } = "desc";
}