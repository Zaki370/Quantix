using Application.Features.Color.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Queries.GetAllColors;

public sealed record GetAllColorsQuery(Language Language)
    : IRequest<List<ColorResponseDto>>;

