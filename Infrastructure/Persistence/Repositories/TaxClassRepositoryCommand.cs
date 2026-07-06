using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class TaxClassRepositoryCommand : GenericRepositoryCommand<TaxClass>, ITaxClassRepositoryCommand
{
    public TaxClassRepositoryCommand(ApplicationDbContext context) : base(context) { }
}