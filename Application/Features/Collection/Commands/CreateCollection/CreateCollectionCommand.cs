using Application.Features.Collection.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.CreateCollection;

public class CreateCollectionCommand : IRequest<CollectionResponseDto>
{
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}