using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalDosageInstruction
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public string Instruction { get; set; } = default!;
}
