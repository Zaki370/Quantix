using Application.Common.Interfaces.Repositories;
using Domain.Entities.Stores;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class StoreRepositoryQuery : GenericRepositoryQuery<Store>, IStoreRepositoryQuery
{
    public StoreRepositoryQuery(ApplicationDbContext db)
        : base(db)
    {
    }
}
