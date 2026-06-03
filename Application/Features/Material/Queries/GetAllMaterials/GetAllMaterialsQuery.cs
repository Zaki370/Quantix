using Application.Features.Material.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Queries.GetAllMaterials;

public sealed record GetAllMaterialsQuery(Language Language)
    : IRequest<List<MaterialResponseDto>>;
