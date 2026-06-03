using Application.Features.Brand.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Queries.GetBrandById;

public class GetBrandByIdQuery : IRequest<BrandResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
}