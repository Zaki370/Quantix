using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class UnitRepositoryCommand : GenericRepositoryCommand<Unit>, IUnitRepositoryCommand
{
    public UnitRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}