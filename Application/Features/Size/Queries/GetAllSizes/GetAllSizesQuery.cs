using Application.Features.Size.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Size.Queries.GetAllSizes;

public sealed record GetAllSizesQuery(Language Language) : IRequest<List<SizeResponseDto>>;
