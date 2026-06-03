using Application.Features.ProductOption.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductOption.Queries.GetAllProductOptions;

public sealed record GetAllProductOptionsQuery(Language Language)
    : IRequest<List<ProductOptionResponseDto>>;
