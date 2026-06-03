using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantImageRepositoryCommand : GenericRepositoryCommand<VariantImage>, IVariantImageRepositoryCommand
{
    public VariantImageRepositoryCommand(ApplicationDbContext context) : base(context) { }
}
