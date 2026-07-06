using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.DeleteCollectionTranslation;

public class DeleteCollectionTranslationCommand : IRequest
{
    public Guid CollectionId { get; set; }

    public Language Language { get; set; }
}