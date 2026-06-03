using Application.Features.Tag.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Queries.GetAllTags;

public record GetAllTagsQuery(Language Language) : IRequest<IEnumerable<TagResponseDto>>;