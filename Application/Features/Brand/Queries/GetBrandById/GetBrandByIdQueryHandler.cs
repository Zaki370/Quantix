using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Brand.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Queries.GetBrandById;

public class GetBrandByIdQueryHandler
    : IRequestHandler<GetBrandByIdQuery, BrandResponseDto>
{
    private readonly IBrandRepositoryQuery _brandQuery;
    private readonly IMapper _mapper;

    public GetBrandByIdQueryHandler(
        IBrandRepositoryQuery brandQuery,
        IMapper mapper)
    {
        _brandQuery = brandQuery;
        _mapper = mapper;
    }

    public async Task<BrandResponseDto> Handle(
        GetBrandByIdQuery request,
        CancellationToken cancellationToken)
    {
        var brand = await _brandQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.BRAND_NOT_FOUND,
                $"Marke mit ID '{request.Id}' wurde nicht gefunden."
            );

        return _mapper.Map<BrandResponseDto>(brand, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
