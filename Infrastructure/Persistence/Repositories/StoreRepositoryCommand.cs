using Application.Common.Interfaces.Repositories;
using Domain.Entities.Stores;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class StoreRepositoryCommand : GenericRepositoryCommand<Store>, IStoreRepositoryCommand
{

    public StoreRepositoryCommand(ApplicationDbContext db)
        : base(db)
    {
    }
}

