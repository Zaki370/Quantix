using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Tag.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Commands.UpdateTag;

public class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand, TagResponseDto>
{
    private readonly ITagRepositoryCommand _tagCommand;
    private readonly ITagRepositoryQuery _tagQuery;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateTagCommandHandler(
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

    public async Task<TagResponseDto> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
    {
        // LOAD
        var tag = await _tagQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TAG_NOT_FOUND);

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, tag);

        // TRANSLATION UPSERT
        var translation = tag.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<TagTranslation>(request);
            translation.TagId = tag.Id;
            tag.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _tagCommand.Update(tag);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<TagResponseDto>(tag, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
