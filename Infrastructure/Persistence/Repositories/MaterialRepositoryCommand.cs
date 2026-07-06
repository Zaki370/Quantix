using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class MaterialRepositoryCommand : GenericRepositoryCommand<Material>, IMaterialRepositoryCommand
{
    public MaterialRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}