using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.SubCategory.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using MediatR;

namespace Application.Features.SubCategory.Commands.CreateSubCategory;

public class CreateSubCategoryCommandHandler
    : IRequestHandler<CreateSubCategoryCommand, SubCategoryResponseDto>
{
    private readonly ISubCategoryRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateSubCategoryCommandHandler(
        ISubCategoryRepositoryCommand repo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<SubCategoryResponseDto> Handle(
        CreateSubCategoryCommand request,
        CancellationToken cancellationToken)
    {
        // CREATE ENTITY
        var entity = _mapper.Map<Domain.Entities.Classification.SubCategory>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<SubCategoryTranslation>(request);
        entity.Translations.Add(translation);

        // SAVE
        await _repo.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<SubCategoryResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
