using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Unit.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using MediatR;

namespace Application.Features.Unit.Commands.CreateUnit;

public class CreateUnitCommandHandler
    : IRequestHandler<CreateUnitCommand, UnitResponseDto>
{
    private readonly IUnitRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateUnitCommandHandler(
        IUnitRepositoryCommand repo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<UnitResponseDto> Handle(
        CreateUnitCommand request,
        CancellationToken cancellationToken)
    {
        // CREATE ENTITY
        var unit = _mapper.Map<Domain.Entities.Classification.Unit>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<UnitTranslation>(request);
        unit.Translations.Add(translation);

        // SAVE
        await _repo.AddAsync(unit, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<UnitResponseDto>(unit, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
