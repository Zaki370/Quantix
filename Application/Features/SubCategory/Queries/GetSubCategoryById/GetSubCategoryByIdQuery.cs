using Application.Features.SubCategory.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.SubCategory.Queries.GetSubCategoryById;

public sealed record GetSubCategoryByIdQuery(Guid Id, Language Language)
    : IRequest<SubCategoryResponseDto>;
