using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariant.Commands.UpdateProductVariant;

public class UpdateProductVariantCommandHandler
    : IRequestHandler<UpdateProductVariantCommand, ProductVariantResponseDto>
{
    private readonly IProductVariantRepositoryCommand _command;
    private readonly IProductVariantRepositoryQuery _query;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public UpdateProductVariantCommandHandler(
        IProductVariantRepositoryCommand command,
        IProductVariantRepositoryQuery query,
        IMapper mapper,
        IUnitOfWork uow)
    {
        _command = command;
        _query = query;
        _mapper = mapper;
        _uow = uow;
    }

    public async Task<ProductVariantResponseDto> Handle(
        UpdateProductVariantCommand request,
        CancellationToken cancellationToken)
    {
        var variant = await _query.GetByIdAsync(request.Id, cancellationToken);

        _mapper.Map(request, variant);

        _command.Update(variant, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductVariantResponseDto>(variant, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
