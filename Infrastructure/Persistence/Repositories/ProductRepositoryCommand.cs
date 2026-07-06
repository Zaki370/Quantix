using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProductRepositoryCommand
    : GenericRepositoryCommand<Product>, IProductRepositoryCommand
{
    public ProductRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}