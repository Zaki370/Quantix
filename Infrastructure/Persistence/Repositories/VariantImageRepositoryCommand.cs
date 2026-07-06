using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantImageRepositoryCommand : GenericRepositoryCommand<ProductVariantImage>, IVariantImageRepositoryCommand
{
    public VariantImageRepositoryCommand(ApplicationDbContext context) : base(context) { }
}
