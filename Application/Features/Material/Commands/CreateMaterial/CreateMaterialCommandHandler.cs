using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Material.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using MediatR;

namespace Application.Features.Material.Commands.CreateMaterial;

public class CreateMaterialCommandHandler
    : IRequestHandler<CreateMaterialCommand, MaterialResponseDto>
{
    private readonly IMaterialRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateMaterialCommandHandler(
        IMaterialRepositoryCommand repo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<MaterialResponseDto> Handle(
        CreateMaterialCommand request,
        CancellationToken cancellationToken)
    {
        // CREATE ENTITY
        var material = _mapper.Map<Domain.Entities.Classification.Material>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<MaterialTranslation>(request);
        material.Translations.Add(translation);

        // SAVE
        await _repo.AddAsync(material, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<MaterialResponseDto>(material, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
