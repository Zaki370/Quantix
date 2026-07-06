using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ShippingClassRepositoryCommand : GenericRepositoryCommand<ShippingClass>, IShippingClassRepositoryCommand
{
    public ShippingClassRepositoryCommand(ApplicationDbContext context) : base(context) { }
}