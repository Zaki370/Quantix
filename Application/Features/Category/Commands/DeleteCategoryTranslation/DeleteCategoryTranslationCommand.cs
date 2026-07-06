using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.DeleteCategoryTranslation;

public class DeleteCategoryTranslationCommand : IRequest
{
    public Guid CategoryId { get; set; }

    public Language Language { get; set; }
}