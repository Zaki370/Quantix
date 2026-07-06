namespace Domain.Entities.Electronic;

public class ProductElectronicCompatibility
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string CompatibleWith { get; set; } = default!;
}
