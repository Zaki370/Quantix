using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Addresses.Dtos;
using AutoMapper;
using Domain.Entities.Customers;
using MediatR;

namespace Application.Features.Addresses.Commands.CreateAddress;

public class CreateAddressCommandHandler
    : IRequestHandler<CreateAddressCommand, AddressResponseDto>
{
    private readonly IAddressRepositoryCommand _command;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateAddressCommandHandler(
        IAddressRepositoryCommand command,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<AddressResponseDto> Handle(
        CreateAddressCommand request,
        CancellationToken cancellationToken)
    {
        // Map to entity
        var entity = _mapper.Map<Address>(request);

        // Save
        await _command.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // Return DTO
        return _mapper.Map<AddressResponseDto>(entity);
    }
}
