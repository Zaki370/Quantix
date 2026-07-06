using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalApproval
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public string Authority { get; set; } = default!;
    public string ApprovalNumber { get; set; } = default!;
}
