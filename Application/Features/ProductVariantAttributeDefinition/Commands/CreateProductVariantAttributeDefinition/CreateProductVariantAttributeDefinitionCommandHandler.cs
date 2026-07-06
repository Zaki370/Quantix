using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeDefinition.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariantAttributeDefinition.Commands.CreateProductVariantAttributeDefinition;

public class CreateProductVariantAttributeDefinitionCommandHandler
    : IRequestHandler<CreateProductVariantAttributeDefinitionCommand, ProductVariantAttributeDefinitionResponseDto>
{
    private readonly IProductVariantAttributeDefinitionRepositoryCommand _command;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public CreateProductVariantAttributeDefinitionCommandHandler(
        IProductVariantAttributeDefinitionRepositoryCommand command,
        IMapper mapper,
        IUnitOfWork uow)
    {
        _command = command;
        _mapper = mapper;
        _uow = uow;
    }

    public async Task<ProductVariantAttributeDefinitionResponseDto> Handle(
        CreateProductVariantAttributeDefinitionCommand request,
        CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Domain.Entities.Catalog.Attributes.ProductVariantAttributeDefinition>(request);

        await _command.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductVariantAttributeDefinitionResponseDto>(entity);
    }
}
