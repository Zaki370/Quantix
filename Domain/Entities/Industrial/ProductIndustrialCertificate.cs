using Domain.Entities.Catalog;
using Domain.Enums;

namespace Domain.Entities.Industrial;

public class ProductIndustrialCertificate
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public CertificateType CertificateType { get; set; } = default!;
    public string FileUrl { get; set; } = default!;
}
