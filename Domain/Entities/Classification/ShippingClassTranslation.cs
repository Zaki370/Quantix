using Domain.Enums;

namespace Domain.Entities.Classification;

public class ShippingClassTranslation
{
    public Guid Id { get; set; }

    public Guid ShippingClassId { get; set; }
    public ShippingClass ShippingClass { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}