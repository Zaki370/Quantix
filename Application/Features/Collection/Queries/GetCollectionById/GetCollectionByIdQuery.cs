using Application.Features.Category.Dtos;
using Application.Features.Collection.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Queries.GetCollectionById;

public record GetCollectionByIdQuery(Guid Id, Language Language)
    : IRequest<CollectionResponseDto>;