using Application.Features.Category.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Queries.GetCategoryById;

public record GetCategoryByIdQuery(Guid Id, Language Language)
    : IRequest<CategoryResponseDto>;