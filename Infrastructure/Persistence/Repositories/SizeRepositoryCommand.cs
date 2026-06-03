using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class SizeRepositoryCommand : GenericRepositoryCommand<Size>, ISizeRepositoryCommand
{
    public SizeRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}