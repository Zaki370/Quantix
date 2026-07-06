using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Commands.DeleteColorTranslation;

public class DeleteColorTranslationCommand : IRequest
{
    public Guid ColorId { get; set; }

    public Language Language { get; set; }
}