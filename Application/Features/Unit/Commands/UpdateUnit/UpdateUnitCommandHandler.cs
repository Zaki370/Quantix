using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Unit.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.Unit.Commands.UpdateUnit;

public class UpdateUnitCommandHandler
    : IRequestHandler<UpdateUnitCommand, UnitResponseDto>
{
    private readonly IUnitRepositoryCommand _repo;
    private readonly IUnitRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateUnitCommandHandler(
        IUnitRepositoryCommand repo,
        IUnitRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<UnitResponseDto> Handle(
        UpdateUnitCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var unit = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.UNIT_NOT_FOUND);

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, unit);
        unit.UpdatedAt = DateTime.UtcNow;

        // TRANSLATION UPSERT
        var translation = unit.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<UnitTranslation>(request);
            translation.UnitId = unit.Id;
            unit.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _repo.Update(unit, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<UnitResponseDto>(unit, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
