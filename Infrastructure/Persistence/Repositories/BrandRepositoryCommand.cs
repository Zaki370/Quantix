using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class BrandRepositoryCommand : GenericRepositoryCommand<Brand>, IBrandRepositoryCommand
{
    public BrandRepositoryCommand(ApplicationDbContext context) : base(context) { }
}