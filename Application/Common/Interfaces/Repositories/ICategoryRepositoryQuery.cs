using Domain.Entities.Classification;
using Domain.Enums;

namespace Application.Common.Interfaces.Repositories;

public interface ICategoryRepositoryQuery : ITranslationRepositoryQuery<Category, CategoryTranslation>
{
    Task<bool> ExistsByNameAsync(string name, Language language, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Language language, CancellationToken cancellationToken = default, Guid? excludeBrandId = null);
}
