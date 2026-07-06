using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Material.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Commands.UpdateMaterialTranslation;

public class UpdateMaterialTranslationCommandHandler
    : IRequestHandler<UpdateMaterialTranslationCommand, MaterialResponseDto>
{
    private readonly IMaterialRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateMaterialTranslationCommandHandler(
        IMaterialRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<MaterialResponseDto> Handle(
        UpdateMaterialTranslationCommand request,
        CancellationToken cancellationToken)
    {
        var material = await _query.GetByIdAsync(
            request.MaterialId,
            cancellationToken)
            ?? throw new ValidationException(
                ErrorCode.MATERIAL_NOT_FOUND);

        var translation = material.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = new MaterialTranslation
            {
                MaterialId = material.Id,
                Language = request.Language
            };

            material.Translations.Add(translation);
        }

        translation.Language = request.Language;

        _mapper.Map(request, translation);

        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<MaterialResponseDto>(material);
    }
}