using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Collection.Dtos;
using AutoMapper;
using Domain.Entities;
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
        // LOAD
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.COLLECTION_NOT_FOUND,
                $"Kollektion mit ID '{request.Id}' wurde nicht gefunden."
            );

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, entity);
        entity.UpdatedAt = DateTime.UtcNow;

        // TRANSLATION UPSERT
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

        // SAVE
        _command.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<CollectionResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
