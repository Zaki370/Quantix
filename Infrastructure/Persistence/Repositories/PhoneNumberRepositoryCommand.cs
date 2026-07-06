using Application.Common.Interfaces.Repositories;
using Domain.Entities.Customers;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class PhoneNumberRepositoryCommand : GenericRepositoryCommand<PhoneNumber>, IPhoneNumberRepositoryCommand
{
    public PhoneNumberRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }
}