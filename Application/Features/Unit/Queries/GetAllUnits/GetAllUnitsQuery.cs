using Application.Features.Unit.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Unit.Queries.GetAllUnits;

public sealed record GetAllUnitsQuery(Language Language)
    : IRequest<List<UnitResponseDto>>;
