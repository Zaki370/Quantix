using Application.Features.SubCategory.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.SubCategory.Queries.GetAllSubCategories;

public sealed record GetAllSubCategoriesQuery(Language Language)
    : IRequest<List<SubCategoryResponseDto>>;
