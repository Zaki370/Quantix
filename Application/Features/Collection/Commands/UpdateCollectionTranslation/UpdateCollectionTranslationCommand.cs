using Application.Features.Collection.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.UpdateCollectionTranslation;

public class UpdateCollectionTranslationCommand : IRequest<CollectionResponseDto>
{
    public Guid CollectionId { get; set; }

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}