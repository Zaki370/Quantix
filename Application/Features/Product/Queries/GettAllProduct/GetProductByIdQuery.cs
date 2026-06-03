using Application.Features.Product.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Product.Queries.GettAllProduct;

public class GetProductByIdQuery : IRequest<ProductResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
}
