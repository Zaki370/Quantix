using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductOption.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductOption.Queries.GetProductOptionById;

public sealed class GetProductOptionByIdQueryHandler
    : IRequestHandler<GetProductOptionByIdQuery, ProductOptionResponseDto>
{
    private readonly IProductOptionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetProductOptionByIdQueryHandler(
        IProductOptionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<ProductOptionResponseDto> Handle(
        GetProductOptionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var option = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (option is null)
            throw new NotFoundException(ErrorCode.PRODUCTOPTION_NOT_FOUND);

        return _mapper.Map<ProductOptionResponseDto>(option, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
