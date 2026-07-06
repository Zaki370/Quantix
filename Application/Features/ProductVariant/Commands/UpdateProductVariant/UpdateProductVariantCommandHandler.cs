using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariant.Commands.UpdateProductVariant;

public class UpdateProductVariantCommandHandler
    : IRequestHandler<UpdateProductVariantCommand, ProductVariantResponseDto>
{
    private readonly IProductVariantRepositoryCommand _command;
    private readonly IProductVariantRepositoryQuery _query;
    private readonly IProductRepositoryQuery _productQuery;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public UpdateProductVariantCommandHandler(
        IProductVariantRepositoryCommand command,
        IProductVariantRepositoryQuery query,
        IProductRepositoryQuery productQuery,
        IMapper mapper,
        IUnitOfWork uow)
    {
        _command = command;
        _query = query;
        _productQuery = productQuery;
        _mapper = mapper;
        _uow = uow;
    }

    public async Task<ProductVariantResponseDto> Handle(
    UpdateProductVariantCommand request,
    CancellationToken cancellationToken)
    {
        var variant = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.PRODUCTVARIANT_NOT_FOUND);

        // Optional aber empfohlen: Product prüfen (Sicherheit)
        var product = await _productQuery.GetByIdAsync(variant.ProductId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.PRODUCT_NOT_FOUND);

        _mapper.Map(request, variant);

        _command.Update(variant, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductVariantResponseDto>(variant);
    }
}
