using Application.Common.Interfaces.Repositories;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

    
public class MfaEnrollmentDraftRepositoryQuery : GenericRepositoryQuery<MfaEnrollmentDraft>, IMfaEnrollmentDraftRepositoryQuery
{
    public MfaEnrollmentDraftRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }
}