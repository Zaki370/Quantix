using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalWarning
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public string Warning { get; set; } = default!;
}
