using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeOption.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariantAttributeOption.Commands.CreateProductVariantAttributeOption;

public class CreateProductVariantAttributeOptionCommandHandler
    : IRequestHandler<CreateProductVariantAttributeOptionCommand, ProductVariantAttributeOptionResponseDto>
{
    private readonly IProductVariantAttributeOptionRepositoryCommand _command;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateProductVariantAttributeOptionCommandHandler(
        IProductVariantAttributeOptionRepositoryCommand command,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductVariantAttributeOptionResponseDto> Handle(
        CreateProductVariantAttributeOptionCommand request,
        CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Domain.Entities.Catalog.Attributes.ProductVariantAttributeOption>(request);

        await _command.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductVariantAttributeOptionResponseDto>(entity);
    }
}
