using Application.Dtos;
using MediatR;

namespace Application.Features.Admin.Queries.GetCustomers;

public class GetCustomersQuery : IRequest<List<CustomerDto>>
{
}