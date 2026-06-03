using Application.Common.Interfaces.Repositories;
using Application.Features.Tag.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Tag.Queries.GetAllTags;

public class GetAllTagsQueryHandler
    : IRequestHandler<GetAllTagsQuery, IEnumerable<TagResponseDto>>
{
    private readonly ITagRepositoryQuery _tagQuery;
    private readonly IMapper _mapper;

    public GetAllTagsQueryHandler(
        ITagRepositoryQuery tagQuery,
        IMapper mapper)
    {
        _tagQuery = tagQuery;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TagResponseDto>> Handle(
        GetAllTagsQuery request,
        CancellationToken cancellationToken)
    {
        var tags = await _tagQuery.GetAllAsync(cancellationToken);

        return tags.Select(tag =>
            _mapper.Map<TagResponseDto>(tag, opt =>
            {
                opt.Items["lang"] = request.Language;
            })
        );
    }
}
