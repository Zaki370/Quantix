using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Tag.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Queries.GetTagById;

public class GetTagByIdQueryHandler
    : IRequestHandler<GetTagByIdQuery, TagResponseDto>
{
    private readonly ITagRepositoryQuery _tagQuery;
    private readonly IMapper _mapper;

    public GetTagByIdQueryHandler(
        ITagRepositoryQuery tagQuery,
        IMapper mapper)
    {
        _tagQuery = tagQuery;
        _mapper = mapper;
    }

    public async Task<TagResponseDto> Handle(
        GetTagByIdQuery request,
        CancellationToken cancellationToken)
    {
        var tag = await _tagQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TAG_NOT_FOUND);

        return _mapper.Map<TagResponseDto>(tag, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
