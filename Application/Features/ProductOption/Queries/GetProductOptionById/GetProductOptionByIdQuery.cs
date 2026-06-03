using Application.Features.ProductOption.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductOption.Queries.GetProductOptionById;

public sealed record GetProductOptionByIdQuery(Guid Id, Language Language)
    : IRequest<ProductOptionResponseDto>;
