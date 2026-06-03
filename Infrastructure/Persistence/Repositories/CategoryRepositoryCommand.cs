using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class CategoryRepositoryCommand : GenericRepositoryCommand<Category>, ICategoryRepositoryCommand
{
    public CategoryRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }
}

