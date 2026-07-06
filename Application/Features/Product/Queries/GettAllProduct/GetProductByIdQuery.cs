using Application.Features.Product.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Product.Queries.GetProductById;

public class GetProductByIdQuery : IRequest<ProductResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
}
