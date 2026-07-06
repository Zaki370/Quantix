using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.SubCategory.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.SubCategory.Commands.UpdateSubCategory;

public class UpdateSubCategoryCommandHandler
    : IRequestHandler<UpdateSubCategoryCommand, SubCategoryResponseDto>
{
    private readonly ISubCategoryRepositoryCommand _repo;
    private readonly ISubCategoryRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateSubCategoryCommandHandler(
        ISubCategoryRepositoryCommand repo,
        ISubCategoryRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<SubCategoryResponseDto> Handle(
        UpdateSubCategoryCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.SUBCATEGORY_NOT_FOUND);

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, entity);

        // TRANSLATION UPSERT
        var translation = entity.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<SubCategoryTranslation>(request);
            translation.SubCategoryId = entity.Id;
            entity.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _repo.Update(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<SubCategoryResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
