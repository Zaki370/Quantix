using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Collection.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.UpdateCollectionTranslation;

public class UpdateCollectionTranslationCommandHandler
    : IRequestHandler<UpdateCollectionTranslationCommand, CollectionResponseDto>
{
    private readonly ICollectionRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateCollectionTranslationCommandHandler(
        ICollectionRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CollectionResponseDto> Handle(
        UpdateCollectionTranslationCommand request,
        CancellationToken cancellationToken)
    {
        // Collection laden (Translations werden mitgeladen)
        var collection = await _query.GetByIdAsync(
            request.CollectionId,
            cancellationToken)
            ?? throw new ValidationException(
                ErrorCode.COLLECTION_NOT_FOUND);

        // Translation für die gewünschte Sprache holen
        var translation = collection.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        // Falls keine existiert → neue anlegen
        if (translation == null)
        {
            translation = new CollectionTranslation
            {
                CollectionId = collection.Id,
                Language = request.Language
            };

            collection.Translations.Add(translation);
        }

        // Translation aktualisieren
        _mapper.Map(request, translation);

        // Änderungen speichern
        await _uow.SaveChangesAsync(cancellationToken);

        // DTO zurückgeben
        return _mapper.Map<CollectionResponseDto>(collection);
    }
}