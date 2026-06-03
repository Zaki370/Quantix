using MediatR;

namespace Application.Features.VariantImage.Commands.UpdateVariantImage;

public record UpdateVariantImageCommand(
    Guid Id,
    string Url,
    int DisplayOrder,
    bool IsDefault
) : IRequest<bool>;
