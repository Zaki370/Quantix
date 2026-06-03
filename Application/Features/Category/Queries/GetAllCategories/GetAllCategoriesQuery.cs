using Application.Features.Category.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Queries.GetAllCategories;

public record GetAllCategoriesQuery(Language Language)
    : IRequest<IReadOnlyList<CategoryResponseDto>>;