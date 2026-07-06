using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Color.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Commands.UpdateColorTranslation;

public class UpdateColorTranslationCommandHandler
    : IRequestHandler<UpdateColorTranslationCommand, ColorResponseDto>
{
    private readonly IColorRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateColorTranslationCommandHandler(
        IColorRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ColorResponseDto> Handle(
        UpdateColorTranslationCommand request,
        CancellationToken cancellationToken)
    {
        var color = await _query.GetByIdAsync(
            request.ColorId,
            cancellationToken)
            ?? throw new ValidationException(
                ErrorCode.COLOR_NOT_FOUND);

        var translation = color.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = new ColorTranslation
            {
                ColorId = color.Id,
                Language = request.Language
            };

            color.Translations.Add(translation);
        }

        translation.Language = request.Language;

        _mapper.Map(request, translation);

        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ColorResponseDto>(color);
    }
}