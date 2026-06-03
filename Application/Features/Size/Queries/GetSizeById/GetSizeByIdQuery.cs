using Application.Features.Size.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Size.Queries.GetSizeById;

public sealed record GetSizeByIdQuery(Guid Id, Language Language) : IRequest<SizeResponseDto>;
