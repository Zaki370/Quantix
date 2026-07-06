using Domain.Entities.Catalog;

namespace Domain.Entities.Sales;

public class ProductReview
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int Rating { get; set; }
    public string Comment { get; set; } = default!;
    public ICollection<ProductReviewImage> Images { get; set; } = new List<ProductReviewImage>();
}
