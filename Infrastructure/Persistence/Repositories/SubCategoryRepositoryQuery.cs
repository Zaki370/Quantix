using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class SubCategoryRepositoryQuery : GenericRepositoryQuery<SubCategory>, ISubCategoryRepositoryQuery
{
    public SubCategoryRepositoryQuery(ApplicationDbContext context) 
        : base(context) { }
}