using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Material.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Commands.UpdateMaterial;

public class UpdateMaterialCommandHandler
    : IRequestHandler<UpdateMaterialCommand, MaterialResponseDto>
{
    private readonly IMaterialRepositoryCommand _repo;
    private readonly IMaterialRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateMaterialCommandHandler(
        IMaterialRepositoryCommand repo,
        IMaterialRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<MaterialResponseDto> Handle(
        UpdateMaterialCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var material = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.MATERIAL_NOT_FOUND);

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, material);
        material.UpdatedAt = DateTime.UtcNow;

        // TRANSLATION UPSERT
        var translation = material.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<MaterialTranslation>(request);
            translation.MaterialId = material.Id;
            material.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _repo.Update(material);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<MaterialResponseDto>(material, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
