using Application.Common.Interfaces.Repositories;
using Application.Features.VariantImage.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.VariantImage.Queries.GetAllVariantImages;

public sealed class GetAllVariantImagesQueryHandler
    : IRequestHandler<GetAllVariantImagesQuery, IReadOnlyList<VariantImageResponseDto>>
{
    private readonly IVariantImageRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllVariantImagesQueryHandler(
        IVariantImageRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<VariantImageResponseDto>> Handle(
        GetAllVariantImagesQuery request,
        CancellationToken cancellationToken)
    {
        var images = await _query.GetByVariantIdAsync(request.VariantId, cancellationToken);

        if (images is null || images.Count == 0)
            return Array.Empty<VariantImageResponseDto>();

        return _mapper.Map<IReadOnlyList<VariantImageResponseDto>>(images);
    }
}
