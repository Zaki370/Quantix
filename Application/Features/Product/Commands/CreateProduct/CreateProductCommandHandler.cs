using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Product.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Product.Commands.CreateProduct;

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, ProductResponseDto>
{
    private readonly IProductRepositoryCommand _command;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _uow;

    public CreateProductCommandHandler(
        IProductRepositoryCommand command,
        IMapper mapper,
        IUnitOfWork uow)
    {
        _command = command;
        _mapper = mapper;
        _uow = uow;
    }

    public async Task<ProductResponseDto> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = _mapper.Map<Domain.Entities.Product>(request);

        await _command.AddAsync(product, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return _mapper.Map<ProductResponseDto>(product, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
