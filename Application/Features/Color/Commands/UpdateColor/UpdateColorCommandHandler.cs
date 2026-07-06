using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Color.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Commands.UpdateColor;

public class UpdateColorCommandHandler
    : IRequestHandler<UpdateColorCommand, ColorResponseDto>
{
    private readonly IColorRepositoryCommand _repo;
    private readonly IColorRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateColorCommandHandler(
        IColorRepositoryCommand repo,
        IColorRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ColorResponseDto> Handle(
        UpdateColorCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var color = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.COLOR_NOT_FOUND);

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, color);
        color.UpdatedAt = DateTime.UtcNow;

        // TRANSLATION UPSERT
        var translation = color.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<ColorTranslation>(request);
            translation.ColorId = color.Id;
            color.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _repo.Update(color);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<ColorResponseDto>(color, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
