using Application.Common.Interfaces.Repositories;

namespace Application.Common.Interfaces;

/// <summary>
/// Unit of Work für Transaction Management
/// </summary>
public interface IUnitOfWork
{
    IProductRepositoryCommand Products { get; }
    IAddressRepositoryCommand Addresses { get; }
    IBrandRepositoryCommand Brands { get; }
    ICategoryRepositoryCommand Categories { get; }
    ISubCategoryRepositoryCommand SubCategories { get; }
    ICollectionRepositoryCommand Collections { get; }
    IRefreshTokenRepositoryCommand RefreshTokens { get; }
    IShippingClassRepositoryCommand ShippingClasses { get; }
    IProductVariantRepositoryCommand ProductVariants { get; }
    IProductImageRepositoryCommand ProductImages { get; }
    IWarehouseRepositoryCommand Warehouses { get; }
    IStockBatchRepositoryCommand StockBatches { get; }
    IAppSettingsRepositoryCommand AppSettings { get; }
    IProductStoreRepositoryCommand ProductStores { get; }
    IVariantStorePriceRepositoryCommand VariantStorePrices { get; }
    IVariantStockRepositoryCommand VariantStocks { get; }
    IVariantTierPriceRepositoryCommand VariantTierPrices { get; }
    IProductOptionRepositoryCommand ProductOptions { get; }
    IProductOptionValueRepositoryCommand ProductOptionValues { get; }
    IColorRepositoryCommand Colors { get; }
    IMaterialRepositoryCommand Materials { get; }
    ISizeRepositoryCommand Sizes { get; }
    IUnitRepositoryCommand Units { get; }
    IStoreRepositoryCommand Stores { get; }
    ITagRepositoryCommand Tags { get; }
    ITaxClassRepositoryCommand TaxClasses { get; }
    IUserRepositoryCommand Users { get; }
    IProductVariantAttributeDefinitionRepositoryCommand ProductAttributeDefinitions { get; }
    IProductVariantAttributeOptionRepositoryCommand ProductAttributeOptions { get; }
    IPhoneNumberRepositoryCommand PhoneNumbers { get; }

    /// <summary>
    /// Speichert alle Änderungen in einer Transaction
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}