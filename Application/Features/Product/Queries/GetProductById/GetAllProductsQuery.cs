using Application.Features.Product.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Product.Queries.GetProductById;

public class GetAllProductsQuery : IRequest<List<ProductResponseDto>>
{
    public Language Language { get; set; }
}

