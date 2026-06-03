using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class InviteTokenRepositoryQuery : GenericRepositoryQuery<InviteToken>, IInviteTokenRepositoryQuery
{
    public InviteTokenRepositoryQuery(ApplicationDbContext context) 
        : base(context)
    {
    }

    public async Task<InviteToken?> GetValidTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await Query
            .FirstOrDefaultAsync(x => x.Token == token && !x.IsUsed && x.ExpiresAt > DateTime.UtcNow,
                cancellationToken);
    }

    public async Task<bool> HasValidInviteAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Query
            .AnyAsync(x => x.Email == email && !x.IsUsed && x.ExpiresAt > DateTime.UtcNow,
                cancellationToken);
    }
}