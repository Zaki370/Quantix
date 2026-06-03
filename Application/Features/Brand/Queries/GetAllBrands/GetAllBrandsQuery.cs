using Application.Features.Brand.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Queries.GetAllBrands;

public class GetAllBrandsQuery : IRequest<IEnumerable<BrandResponseDto>> {
    public Language Language { get; set; }
}