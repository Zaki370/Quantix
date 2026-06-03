using Application.Features.Unit.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Unit.Queries.GetUnitById;

public sealed record GetUnitByIdQuery(Guid Id, Language Language)
    : IRequest<UnitResponseDto>;
