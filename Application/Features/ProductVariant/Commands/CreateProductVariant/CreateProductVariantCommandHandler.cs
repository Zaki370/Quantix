using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariant.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.ProductVariant.Commands.CreateProductVariant;

public class CreateProductVariantCommandHandler
    : IRequestHandler<CreateProductVariantCommand, ProductVariantResponseDto>
{
    private readonly IProductVariantRepositoryCommand _command;
    private readonly IMapper _mapper;

    public CreateProductVariantCommandHandler(
        IProductVariantRepositoryCommand command,
        IMapper mapper)
    {
        _command = command;
        _mapper = mapper;
    }

    public async Task<ProductVariantResponseDto> Handle(
        CreateProductVariantCommand request,
        CancellationToken cancellationToken)
    {
        var variant = _mapper.Map<Domain.Entities.ProductVariant>(request);

        await _command.AddAsync(variant, cancellationToken);

        return _mapper.Map<ProductVariantResponseDto>(variant, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
