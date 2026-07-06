using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class CollectionRepositoryCommand : GenericRepositoryCommand<Collection>, ICollectionRepositoryCommand
{
    public CollectionRepositoryCommand(ApplicationDbContext context) : base(context) { }
}