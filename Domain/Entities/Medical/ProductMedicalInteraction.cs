using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalInteraction
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public string InteractionWith { get; set; } = default!;
    public string Description { get; set; } = default!;
}
