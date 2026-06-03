using MediatR;

namespace Application.Features.VariantImage.Commands.DeleteVariantImage;

public record DeleteVariantImageCommand(Guid Id) : IRequest<bool>;


