using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Collection.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.UpdateCollection;

public class UpdateCollectionCommandHandler
    : IRequestHandler<UpdateCollectionCommand, CollectionResponseDto>
{
    private readonly ICollectionRepositoryCommand _command;
    private readonly ICollectionRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateCollectionCommandHandler(
        ICollectionRepositoryCommand command,
        ICollectionRepositoryQuery query,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CollectionResponseDto> Handle(
        UpdateCollectionCommand request,
        CancellationToken cancellationToken)
    {
        // 1) Laden inkl. Translation
        var entity = await _query.GetByIdWithTranslationAsync(request.Id, request.Language, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.COLLECTION_NOT_FOUND,
                $"Kollektion mit ID '{request.Id}' wurde nicht gefunden."
            );

        // 2) Basisdaten aktualisieren
        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        // 3) Translation upsert
        var translation = entity.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<CollectionTranslation>(request);
            translation.CollectionId = entity.Id;
            entity.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // 4) Speichern & committen
        _command.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5) Response mit Language-Fallback
        return _mapper.Map<CollectionResponseDto>(entity);
    }
}
