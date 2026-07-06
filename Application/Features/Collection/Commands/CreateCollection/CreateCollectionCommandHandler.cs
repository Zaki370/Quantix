using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Collection.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.CreateCollection;

public class CreateCollectionCommandHandler
    : IRequestHandler<CreateCollectionCommand, CollectionResponseDto>
{
    private readonly ICollectionRepositoryCommand _command;
    private readonly ICollectionRepositoryQuery _query;
    private readonly ISlugService _slugService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateCollectionCommandHandler(
        ICollectionRepositoryCommand command,
        ICollectionRepositoryQuery query,
        ISlugService slugService,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _slugService = slugService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CollectionResponseDto> Handle(
        CreateCollectionCommand request,
        CancellationToken cancellationToken)
    {
        // 1) Slug automatisch generieren
        var slug = await _slugService.GenerateUniqueSlugAsync(
            request.Name,
            cancellationToken);

        // 2) Entity erstellen
        var entity = _mapper.Map<Domain.Entities.Catalog.Collection>(request);
        entity.Slug = slug;

        // 3) Translation erstellen
        var translation = _mapper.Map<CollectionTranslation>(request);
        entity.Translations.Add(translation);

        // 4) Speichern & committen
        await _command.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5) Response zurückgeben
        return _mapper.Map<CollectionResponseDto>(entity);
    }
}
