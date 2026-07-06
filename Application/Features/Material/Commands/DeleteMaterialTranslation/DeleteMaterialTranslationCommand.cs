using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Commands.DeleteMaterialTranslation;

public class DeleteMaterialTranslationCommand : IRequest
{
    public Guid MaterialId { get; set; }

    public Language Language { get; set; }
}