using Domain.Entities.Catalog;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class SubCategory : IHasTranslations<SubCategoryTranslation>
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<SubCategoryTranslation> Translations { get; set; } = new List<SubCategoryTranslation>();

    // =========================
    // Aktuele translation
    // =========================

    public SubCategoryTranslation? Translation
        => Translations.FirstOrDefault();
}
