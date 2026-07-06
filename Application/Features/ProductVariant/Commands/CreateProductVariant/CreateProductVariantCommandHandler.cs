using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariant.Commands.CreateProductVariant;

public class CreateProductVariantCommandHandler
    : IRequestHandler<CreateProductVariantCommand, ProductVariantResponseDto>
{
    private readonly IProductVariantRepositoryCommand _command;
    private readonly IProductVariantRepositoryQuery _query;
    private readonly IProductRepositoryQuery _productQuery;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateProductVariantCommandHandler(
        IProductVariantRepositoryCommand command,
        IProductVariantRepositoryQuery query,
        IProductRepositoryQuery productQuery,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _productQuery = productQuery;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductVariantResponseDto> Handle(
    CreateProductVariantCommand request,
    CancellationToken cancellationToken)
    {
        // 1. Product prüfen (Variant darf nie ohne Product existieren)
        var product = await _productQuery.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.PRODUCT_NOT_FOUND);

        // 2. Optional: SKU Check (falls du SKU hast)
        if (await _query.SkuExistsAsync(request.Sku, cancellationToken))
            throw new ValidationException(ErrorCode.PRODUCTVARIANT_SKU_ALREADY_EXISTS);

        // 3. Variant erstellen
        var variant = _mapper.Map<Domain.Entities.Catalog.ProductVariant>(request);

        // 4. Sicherstellen, dass Relation korrekt gesetzt ist
        variant.ProductId = product.Id;

        // 5. Speichern
        await _command.AddAsync(variant, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // 6. Response
        return _mapper.Map<ProductVariantResponseDto>(variant);
    }
}
