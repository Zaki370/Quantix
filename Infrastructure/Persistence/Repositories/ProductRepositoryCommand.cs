using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductRepositoryCommand
    : GenericRepositoryCommand<Product>, IProductRepositoryCommand
{
    public ProductRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}