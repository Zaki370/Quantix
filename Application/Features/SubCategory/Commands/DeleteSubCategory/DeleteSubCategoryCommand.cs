using MediatR;

namespace Application.Features.SubCategory.Commands.DeleteSubCategory;

public sealed record DeleteSubCategoryCommand(Guid Id) : IRequest<bool>;
