using Application.Features.VariantImage.Dtos;
using MediatR;

namespace Application.Features.VariantImage.Queries.GetVantageImagesById;

public record GetVariantImageByIdQuery(Guid Id)
    : IRequest<VariantImageResponseDto>;
