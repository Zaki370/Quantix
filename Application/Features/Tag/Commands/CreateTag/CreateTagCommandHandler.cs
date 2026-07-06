using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Tag.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Commands.CreateTag;

public class CreateTagCommandHandler
    : IRequestHandler<CreateTagCommand, TagResponseDto>
{
    private readonly ITagRepositoryCommand _tagCommand;
    private readonly ITagRepositoryQuery _tagQuery;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateTagCommandHandler(
        ITagRepositoryCommand tagCommand,
        ITagRepositoryQuery tagQuery,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _tagCommand = tagCommand;
        _tagQuery = tagQuery;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TagResponseDto> Handle(
        CreateTagCommand request,
        CancellationToken cancellationToken)
    {
        // VALIDATION
        if (await _tagQuery.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ConflictException(
                ErrorCode.TAG_NAME_ALREADY_EXISTS,
                $"Ein Tag mit dem Namen '{request.Name}' existiert bereits.");

        // CREATE ENTITY
        var tag = _mapper.Map<Domain.Entities.Catalog.Tag>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<TagTranslation>(request);
        tag.Translations.Add(translation);

        // SAVE
        await _tagCommand.AddAsync(tag, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<TagResponseDto>(tag, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
