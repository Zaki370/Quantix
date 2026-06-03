using Application.Features.Collection.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Queries.GetAllCollections;

public record GetAllCollectionsQuery(Language Language) : IRequest<IEnumerable<CollectionResponseDto>>;