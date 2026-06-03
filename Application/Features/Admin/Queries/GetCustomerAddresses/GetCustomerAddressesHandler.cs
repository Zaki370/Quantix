using Application.Common.Interfaces.Repositories;
using Application.Features.Addresses.Dtos;
using MediatR;

namespace Application.Features.Admin.Queries.GetCustomerAddresses;

public class GetCustomerAddressesHandler : IRequestHandler<GetCustomerAddressesQuery, List<AddressDto>>
{
    private readonly IAddressRepositoryQuery _addressQuery;

    public GetCustomerAddressesHandler(IAddressRepositoryQuery addressQuery)
    {
        _addressQuery = addressQuery;
    }

    public async Task<List<AddressDto>> Handle(GetCustomerAddressesQuery request, CancellationToken cancellationToken)
    {
        //var addresses = await _addressQuery.GetByUserIdAsync(request.CustomerId, cancellationToken);

        //return addresses.Select(a => new AddressDto
        //{
        //    Id = a.Id,
        //    Name = a.Name,
        //    FirstName = a.FirstName,
        //    LastName = a.LastName,
        //    Street = a.Street,
        //    City = a.City,
        //    PostalCode = a.PostalCode,
        //    Country = a.Country,
        //    IsDefault = a.IsDefault
        //}).ToList();

        throw new NotImplementedException(nameof(GetCustomerAddressesQuery));
    }
}