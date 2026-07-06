using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.DeleteBrandTranslation;

public class DeleteBrandTranslationCommand : IRequest
{
    public Guid BrandId { get; set; }

    public Language Language { get; set; }
}