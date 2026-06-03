using Application.Features.VariantImage.Dtos;
using MediatR;

namespace Application.Features.VariantImage.Commands.CreateVariantImage;

public record CreateVariantImageCommand(
    Guid Id,
    string Url,
    int DisplayOrder,
    bool IsDefault
) : IRequest<VariantImageResponseDto>;
