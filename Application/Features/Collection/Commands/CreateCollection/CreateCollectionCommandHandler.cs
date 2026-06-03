using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Collection.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.CreateCollection;

public class CreateCollectionCommandHandler
    : IRequestHandler<CreateCollectionCommand, CollectionResponseDto>
{
    private readonly ICollectionRepositoryCommand _command;
    private readonly ICollectionRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateCollectionCommandHandler(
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
        CreateCollectionCommand request,
        CancellationToken cancellationToken)
    {
        // VALIDATION
        if (!string.IsNullOrWhiteSpace(request.Slug) &&
            await _query.ExistsBySlugAsync(request.Slug, cancellationToken))
        {
            throw new ConflictException(
                ErrorCode.COLLECTION_SLUG_ALREADY_EXISTS,
                $"Eine Kollektion mit dem Slug '{request.Slug}' existiert bereits.");
        }

        // CREATE ENTITY
        var entity = _mapper.Map<Domain.Entities.Collection>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<CollectionTranslation>(request);
        entity.Translations.Add(translation);

        // SAVE
        await _command.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<CollectionResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
