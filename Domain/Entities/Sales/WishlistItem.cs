using Domain.Entities.Identity;

namespace Domain.Entities.Sales;

public class WishlistItem
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }
    public Guid? ProductVariantId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    //public Product Product { get; set; } = null!;
    //public ProductVariant? ProductVariant { get; set; }
}