using Domain.Entities.Classification;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface IBrandRepositoryQuery : ITranslationRepositoryQuery<Brand, BrandTranslation>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Language language, CancellationToken cancellationToken = default, Guid? excludeBrandId = null);    
}