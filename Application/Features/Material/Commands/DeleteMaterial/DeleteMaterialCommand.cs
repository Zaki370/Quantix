using MediatR;

namespace Application.Features.Material.Commands.DeleteMaterial;

public sealed record DeleteMaterialCommand(Guid Id) : IRequest<bool>;

