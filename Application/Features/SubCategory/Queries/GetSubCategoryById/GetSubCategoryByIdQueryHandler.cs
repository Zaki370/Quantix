using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.SubCategory.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.SubCategory.Queries.GetSubCategoryById;

public class GetSubCategoryByIdQueryHandler
    : IRequestHandler<GetSubCategoryByIdQuery, SubCategoryResponseDto>
{
    private readonly ISubCategoryRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetSubCategoryByIdQueryHandler(
        ISubCategoryRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<SubCategoryResponseDto> Handle(
        GetSubCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.SUBCATEGORY_NOT_FOUND);

        return _mapper.Map<SubCategoryResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
