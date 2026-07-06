namespace Domain.Entities.Sales;

public class ProductReviewImage
{
    public Guid Id { get; set; }
    public Guid ProductReviewId { get; set; }
    public ProductReview ProductReview { get; set; } = default!;
    public string Url { get; set; } = default!;
}
