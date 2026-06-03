using Application.Features.Addresses.Dtos;
using MediatR;

namespace Application.Features.Admin.Queries.GetCustomerAddresses;

public class GetCustomerAddressesQuery : IRequest<List<AddressDto>>
{
    public Guid CustomerId { get; set; }
}