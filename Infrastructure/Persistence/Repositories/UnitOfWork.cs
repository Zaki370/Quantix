using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UnitOfWork> _logger;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(
        ApplicationDbContext context,
        IProductRepositoryCommand products,
        IProductVariantRepositoryCommand productVariants,
        IProductImageRepositoryCommand productImages,
        IWarehouseRepositoryCommand warehouses,
        IStockBatchRepositoryCommand stockBatches,
        IAppSettingsRepositoryCommand appSettings,
        IProductStoreRepositoryCommand productStores,
        IVariantStorePriceRepositoryCommand variantStorePrices,
        IVariantStockRepositoryCommand variantStocks,
        IVariantTierPriceRepositoryCommand variantTierPrices,
        IProductOptionRepositoryCommand productOptions,
        IProductOptionValueRepositoryCommand productOptionValues,
        IColorRepositoryCommand colors,
        IMaterialRepositoryCommand materials,
        ISizeRepositoryCommand sizes,
        ISubCategoryRepositoryCommand subCategories,
        IUnitRepositoryCommand units,
        IStoreRepositoryCommand stores,
        IAddressRepositoryCommand addresses,
        IBrandRepositoryCommand brands,
        ICategoryRepositoryCommand categories,
        ICollectionRepositoryCommand collections,
        IRefreshTokenRepositoryCommand refreshTokens,
        IShippingClassRepositoryCommand shippingClasses,
        ITagRepositoryCommand tags,
        ITaxClassRepositoryCommand taxClasses,
        IUserRepositoryCommand users,
        IProductVariantAttributeDefinitionRepositoryCommand productAttributeDefinitions,
        IProductVariantAttributeOptionRepositoryCommand productAttributeOptions,
        IPhoneNumberRepositoryCommand phoneNumbers,
        ILogger<UnitOfWork> logger)
        
    {
        _context = context;
        _logger = logger;

        Products = products;
        ProductVariants = productVariants;
        ProductImages = productImages;
        Warehouses = warehouses;
        StockBatches = stockBatches;
        AppSettings = appSettings;
        ProductStores = productStores;
        VariantStorePrices = variantStorePrices;
        VariantStocks = variantStocks;
        VariantTierPrices = variantTierPrices;
        ProductOptions = productOptions;
        ProductOptionValues = productOptionValues;
        Colors = colors;
        Materials = materials;
        Sizes = sizes;
        SubCategories = subCategories;
        Units = units;
        Stores = stores;
        Addresses = addresses;
        Brands = brands;
        Categories = categories;
        Collections = collections;
        RefreshTokens = refreshTokens;
        ShippingClasses = shippingClasses;
        Tags = tags;
        TaxClasses = taxClasses;
        Users = users;
        ProductAttributeDefinitions = productAttributeDefinitions;
        ProductAttributeOptions = productAttributeOptions;
        PhoneNumbers = phoneNumbers;
    }

    public IProductRepositoryCommand Products { get; }
    public IAddressRepositoryCommand Addresses { get; }
    public IBrandRepositoryCommand Brands { get; }
    public ICategoryRepositoryCommand Categories { get; }
    public ISubCategoryRepositoryCommand SubCategories { get; }
    public ICollectionRepositoryCommand Collections { get; }
    public IRefreshTokenRepositoryCommand RefreshTokens { get; }
    public IShippingClassRepositoryCommand ShippingClasses { get; }
    public IProductVariantRepositoryCommand ProductVariants { get; }
    public IProductImageRepositoryCommand ProductImages { get; }
    public IWarehouseRepositoryCommand Warehouses { get; }
    public IStockBatchRepositoryCommand StockBatches { get; }
    public IAppSettingsRepositoryCommand AppSettings { get; }
    public IProductStoreRepositoryCommand ProductStores { get; }
    public IVariantStorePriceRepositoryCommand VariantStorePrices { get; }
    public IVariantStockRepositoryCommand VariantStocks { get; }
    public IVariantTierPriceRepositoryCommand VariantTierPrices { get; }
    public IProductOptionRepositoryCommand ProductOptions { get; }
    public IProductOptionValueRepositoryCommand ProductOptionValues { get; }
    public IColorRepositoryCommand Colors { get; }
    public IMaterialRepositoryCommand Materials { get; }
    public ISizeRepositoryCommand Sizes { get; }
    public IUnitRepositoryCommand Units { get; }
    public IStoreRepositoryCommand Stores { get; }
    public ITagRepositoryCommand Tags { get; }
    public ITaxClassRepositoryCommand TaxClasses { get; }
    public IUserRepositoryCommand Users { get; }
    public IProductVariantAttributeDefinitionRepositoryCommand ProductAttributeDefinitions { get; }
    public IProductVariantAttributeOptionRepositoryCommand ProductAttributeOptions {  get; }
    public IPhoneNumberRepositoryCommand PhoneNumbers { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            var baseEx = ex.GetBaseException();
            _logger.LogError(ex, "SaveChangesAsync failed: {Message}", baseEx.Message);

            // Postgres specific details (if available)
                if (baseEx.GetType().FullName == "Npgsql.PostgresException")
            {
                try
                {
                    // Cast via object to avoid dynamic binding on ILogger extensions
                    var pgObj = (object)baseEx;
                    var sqlStateProp = pgObj.GetType().GetProperty("SqlState");
                    var errorCodeProp = pgObj.GetType().GetProperty("ErrorCode");
                    var detailProp = pgObj.GetType().GetProperty("Detail");

                    var sqlState = sqlStateProp?.GetValue(pgObj)?.ToString();
                    var errorCode = errorCodeProp?.GetValue(pgObj)?.ToString();
                    var detail = detailProp?.GetValue(pgObj)?.ToString();

                    _logger.LogError("PostgresException: SqlState={SqlState}, ErrorCode={ErrorCode}, Detail={Detail}", sqlState, errorCode, detail);
                }
                catch { }
            }

            throw;
        }
    }

    public async Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(ct);
        return new EfTransaction(_transaction);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null) return;

        try
        {
            await _transaction.CommitAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            var baseEx = ex.GetBaseException();
            _logger.LogError(ex, "CommitTransactionAsync failed: {Message}", baseEx.Message);
            if (baseEx.GetType().FullName == "Npgsql.PostgresException")
            {
                try
                {
                    var pgObj = (object)baseEx;
                    var sqlStateProp = pgObj.GetType().GetProperty("SqlState");
                    var errorCodeProp = pgObj.GetType().GetProperty("ErrorCode");
                    var detailProp = pgObj.GetType().GetProperty("Detail");

                    var sqlState = sqlStateProp?.GetValue(pgObj)?.ToString();
                    var errorCode = errorCodeProp?.GetValue(pgObj)?.ToString();
                    var detail = detailProp?.GetValue(pgObj)?.ToString();

                    _logger.LogError("PostgresException: SqlState={SqlState}, ErrorCode={ErrorCode}, Detail={Detail}", sqlState, errorCode, detail);
                }
                catch { }
            }

            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null) return;

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}
