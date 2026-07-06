using Application.Features.Addresses.Commands.CreateAddress;
using Application.Features.Addresses.Commands.UpdateAddress;
using Application.Features.Addresses.Dtos;
using AutoMapper;
using Domain.Entities.Customers;

namespace Application.Common.Mappings;

public class AddressProfile : Profile
{
    public AddressProfile()
    {
        // Address → AddressResponseDto
        CreateMap<Address, AddressResponseDto>();

        // CreateAddressCommand → Address
        CreateMap<CreateAddressCommand, Address>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // UpdateAddressCommand → Address
        CreateMap<UpdateAddressCommand, Address>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
    }
}
