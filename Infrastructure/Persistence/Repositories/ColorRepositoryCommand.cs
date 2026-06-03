using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ColorRepositoryCommand : GenericRepositoryCommand<Color>, IColorRepositoryCommand
{

    public ColorRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}