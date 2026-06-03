namespace Application.Features.Category.Commands.DeleteCategory;

using MediatR;

public record DeleteCategoryCommand(Guid Id) : IRequest<bool>;

