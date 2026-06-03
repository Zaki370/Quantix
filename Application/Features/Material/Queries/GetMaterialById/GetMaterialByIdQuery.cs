using Application.Features.Material.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Queries.GetMaterialById;

public sealed record GetMaterialByIdQuery(Guid Id, Language Language)
    : IRequest<MaterialResponseDto>;

