using Application.Features.Tag.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Queries.GetTagById;

public record GetTagByIdQuery(Guid Id, Language Language) : IRequest<TagResponseDto>;