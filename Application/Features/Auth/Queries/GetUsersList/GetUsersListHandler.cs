using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using MediatR;

namespace Application.Features.Auth.Queries.GetUsersList;

public class GetUsersListHandler : IRequestHandler<GetUsersListQuery, PaginatedResult<UserListDto>>
{
    private readonly IUserRepositoryQuery _userQuery;

    public GetUsersListHandler(IUserRepositoryQuery userQuery)
    {
        _userQuery = userQuery;
    }

    public async Task<PaginatedResult<UserListDto>> Handle(GetUsersListQuery request, CancellationToken cancellationToken)
    {
        var users = await _userQuery.GetAllAsync(cancellationToken);
        var filteredUsers = users.AsQueryable();

        // Filter
        if (!string.IsNullOrEmpty(request.Search))
        {
            var search = request.Search.ToLower();
            filteredUsers = filteredUsers.Where(u =>
                u.Email.ToLower().Contains(search) ||
                u.FirstName.ToLower().Contains(search) ||
                u.LastName.ToLower().Contains(search));
        }

        if (!string.IsNullOrEmpty(request.Role))
        {
            filteredUsers = filteredUsers.Where(u => u.Role.ToString() == request.Role);
        }

        if (request.IsActive.HasValue)
        {
            filteredUsers = filteredUsers.Where(u => u.IsActive == request.IsActive.Value);
        }

        // Total Count
        var totalCount = filteredUsers.Count();

        // Sorting
        filteredUsers = ApplySorting(filteredUsers, request.SortBy, request.SortOrder);

        // Pagination
        var items = filteredUsers
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserListDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Role = u.Role.ToString(),
                IsActive = u.IsActive,
                IsEmailConfirmed = u.IsEmailConfirmed,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToList();

        return new PaginatedResult<UserListDto>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalItems = totalCount
        };
    }

    private IQueryable<Domain.Entities.User> ApplySorting(IQueryable<Domain.Entities.User> query, string? sortBy, string? sortOrder)
    {
        var isDescending = sortOrder?.ToLower() == "desc";

        return sortBy?.ToLower() switch
        {
            "email" => isDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
            "firstname" => isDescending ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
            "lastname" => isDescending ? query.OrderByDescending(u => u.LastName) : query.OrderBy(u => u.LastName),
            "role" => isDescending ? query.OrderByDescending(u => u.Role) : query.OrderBy(u => u.Role),
            "lastlogin" => isDescending ? query.OrderByDescending(u => u.LastLoginAt) : query.OrderBy(u => u.LastLoginAt),
            _ => isDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt)
        };
    }
}
