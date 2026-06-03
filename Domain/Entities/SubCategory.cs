namespace Domain.Entities;

public class SubCategory
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<SubCategoryTranslation> Translations { get; set; } = new List<SubCategoryTranslation>();
}
