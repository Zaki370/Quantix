using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using MediatR;

namespace Application.Features.Admin.Queries.GetCustomers;

public class GetCustomersHandler : IRequestHandler<GetCustomersQuery, List<CustomerDto>>
{
    private readonly IUserRepositoryQuery _userQuery;

    public GetCustomersHandler(IUserRepositoryQuery userQuery)
    {
        _userQuery = userQuery;
    }

    public async Task<List<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userQuery.GetAllAsync(cancellationToken);

        return users.Select(u => new CustomerDto
        {
            Id = u.Id,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName
        }).ToList();
    }
}