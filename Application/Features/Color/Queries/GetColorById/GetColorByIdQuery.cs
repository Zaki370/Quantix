using Application.Features.Color.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Queries.GetColorById;

public sealed record GetColorByIdQuery(Guid Id, Language Language)
    : IRequest<ColorResponseDto>;
