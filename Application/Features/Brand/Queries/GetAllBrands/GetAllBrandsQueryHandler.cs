using Application.Common.Interfaces.Repositories;
using Application.Features.Brand.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Brand.Queries.GetAllBrands;

public class GetAllBrandsQueryHandler
    : IRequestHandler<GetAllBrandsQuery, IEnumerable<BrandResponseDto>>
{
    private readonly IBrandRepositoryQuery _brandQuery;
    private readonly IMapper _mapper;

    public GetAllBrandsQueryHandler(
        IBrandRepositoryQuery brandQuery,
        IMapper mapper)
    {
        _brandQuery = brandQuery;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BrandResponseDto>> Handle(
    GetAllBrandsQuery request,
    CancellationToken cancellationToken)
    {
        var brands = await _brandQuery.GetAllAsync(cancellationToken);

        return _mapper.Map<IEnumerable<BrandResponseDto>>(brands, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }

}
