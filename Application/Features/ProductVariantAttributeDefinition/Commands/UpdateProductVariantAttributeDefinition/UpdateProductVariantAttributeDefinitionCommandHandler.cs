using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeDefinition.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariantAttributeDefinition.Commands.UpdateProductVariantAttributeDefinition;

public class UpdateProductVariantAttributeDefinitionCommandHandler
    : IRequestHandler<UpdateProductVariantAttributeDefinitionCommand, ProductVariantAttributeDefinitionResponseDto>
{
    private readonly IProductVariantAttributeDefinitionRepositoryCommand _command;
    private readonly IProductVariantAttributeDefinitionRepositoryQuery _query;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public UpdateProductVariantAttributeDefinitionCommandHandler(
        IProductVariantAttributeDefinitionRepositoryCommand command,
        IProductVariantAttributeDefinitionRepositoryQuery query,
        IMapper mapper,
        IUnitOfWork uow)
    {
        _command = command;
        _query = query;
        _mapper = mapper;
        _uow = uow;
    }

    public async Task<ProductVariantAttributeDefinitionResponseDto> Handle(
        UpdateProductVariantAttributeDefinitionCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (entity == null)
            throw new NotFoundException(ErrorCode.PRODUCTATTRIBUTEDEFINITION_NOT_FOUND);

        _mapper.Map(request, entity);

        _command.Update(entity);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductVariantAttributeDefinitionResponseDto>(entity);
    }
}
