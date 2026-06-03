using Application.Common.Interfaces.Repositories;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MfaEnrollmentDraftRepositoryCommand : GenericRepositoryCommand<MfaEnrollmentDraft>, IMfaEnrollmentDraftRepositoryCommand
{
    public MfaEnrollmentDraftRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }

    public async Task DeleteByEmailAsync(string email)
    {
        var drafts = await _context.MfaEnrollmentDrafts
            .Where(x => x.Email == email)
            .ToListAsync();

        _context.MfaEnrollmentDrafts.RemoveRange(drafts);
    }

    public async Task DeleteByUserIdAsync(Guid userId)
    {
        var drafts = await _context.MfaEnrollmentDrafts
            .Where(x => x.UserId == userId)
            .ToListAsync();

        _context.MfaEnrollmentDrafts.RemoveRange(drafts);
    }
}


