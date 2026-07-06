using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class ProductImageRepositoryCommand : GenericRepositoryCommand<ProductImage>, IProductImageRepositoryCommand
{
    private readonly ApplicationDbContext _context;

    public ProductImageRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    //public async Task AddAsync(ProductImage image, CancellationToken cancellationToken = default)
    //{
    //    await _context.ProductImages.AddAsync(image, cancellationToken);
    //}

    //public async Task AddRangeAsync(IEnumerable<ProductImage> images, CancellationToken cancellationToken = default)
    //{
    //    await _context.ProductImages.AddRangeAsync(images, cancellationToken);
    //}

    //public void Update(ProductImage image)
    //{
    //    _context.ProductImages.Update(image);
    //}

    //public void Delete(ProductImage image)
    //{
    //    _context.ProductImages.Remove(image);
    //}

    //public void DeleteByProductId(Guid productId)
    //{
    //    var images = _context.ProductImages.Where(pi => pi.ProductId == productId);
    //    _context.ProductImages.RemoveRange(images);
    //}
}