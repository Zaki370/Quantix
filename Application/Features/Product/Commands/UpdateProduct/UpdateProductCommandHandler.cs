using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Product.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Product.Commands.UpdateProduct;

public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, ProductResponseDto>
{
    private readonly IProductRepositoryCommand _command;
    private readonly IProductRepositoryQuery _query;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public UpdateProductCommandHandler(
        IProductRepositoryCommand command,
        IProductRepositoryQuery query,
        IMapper mapper,
        IUnitOfWork uow)
    {
        _command = command;
        _query = query;
        _mapper = mapper;
        _uow = uow;
    }

    public async Task<ProductResponseDto> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _query.GetByIdAsync(request.Id, cancellationToken);

        _mapper.Map(request, product);

        _command.Update(product, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return _mapper.Map<ProductResponseDto>(product, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
