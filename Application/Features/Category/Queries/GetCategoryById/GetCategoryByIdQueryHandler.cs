using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Category.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Category.Queries.GetCategoryById;

public class GetCategoryByIdQueryHandler
    : IRequestHandler<GetCategoryByIdQuery, CategoryResponseDto>
{
    private readonly ICategoryRepositoryQuery _repo;
    private readonly IMapper _mapper;

    public GetCategoryByIdQueryHandler(
        ICategoryRepositoryQuery repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<CategoryResponseDto> Handle(
        GetCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        var category = await _repo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(Domain.Enums.ErrorCode.CATEGORY_NOT_FOUND);

        return _mapper.Map<CategoryResponseDto>(category, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
