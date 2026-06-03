using Application.Features.VariantImage.Dtos;
using MediatR;

namespace Application.Features.VariantImage.Queries.GetAllVariantImages;

public record GetAllVariantImagesQuery(Guid VariantId) : IRequest<IReadOnlyList<VariantImageResponseDto>>;
