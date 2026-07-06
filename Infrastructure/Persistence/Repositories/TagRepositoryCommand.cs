using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class TagRepositoryCommand : GenericRepositoryCommand<Tag>, ITagRepositoryCommand
{
    public TagRepositoryCommand(ApplicationDbContext context) : base(context) { }
}