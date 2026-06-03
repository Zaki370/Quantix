using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Addresses.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Addresses.Commands.UpdateAddress;

public class UpdateAddressCommandHandler
    : IRequestHandler<UpdateAddressCommand, AddressResponseDto>
{
    private readonly IAddressRepositoryQuery _query;
    private readonly IAddressRepositoryCommand _command;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateAddressCommandHandler(
        IAddressRepositoryQuery query,
        IAddressRepositoryCommand command,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _command = command;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<AddressResponseDto> Handle(
        UpdateAddressCommand request,
        CancellationToken cancellationToken)
    {
        // Load entity
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ADDRESS_NOT_FOUND);

        // Map updates
        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        // Save
        _command.Update(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // Return DTO
        return _mapper.Map<AddressResponseDto>(entity);
    }
}
