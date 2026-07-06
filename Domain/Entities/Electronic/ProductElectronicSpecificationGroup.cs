namespace Domain.Entities.Electronic;

public class ProductElectronicSpecificationGroup
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public ICollection<ProductElectronicSpecification> Specifications { get; set; } = new List<ProductElectronicSpecification>();
}
