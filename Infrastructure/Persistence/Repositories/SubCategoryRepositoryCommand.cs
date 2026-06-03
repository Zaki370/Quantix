using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class SubCategoryRepositoryCommand
    : GenericRepositoryCommand<SubCategory>, ISubCategoryRepositoryCommand
{
    public SubCategoryRepositoryCommand(ApplicationDbContext context) 
        : base(context) { }
}
