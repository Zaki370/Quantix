using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Infrastructure.Hardware;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Security;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
                      // increase command timeout to avoid transient Npgsql TaskCanceledException for long-running commands
                      .CommandTimeout(180))
                   .EnableSensitiveDataLogging()
                   .EnableDetailedErrors());

        // Repositories - Query
        services.AddScoped(typeof(IGenericRepositoryQuery<>), typeof(GenericRepositoryQuery<>));
        services.AddScoped<IUserRepositoryQuery, UserRepositoryQuery>();
        services.AddScoped<IRefreshTokenRepositoryQuery, RefreshTokenRepositoryQuery>();
        services.AddScoped<IInviteTokenRepositoryQuery, InviteTokenRepositoryQuery>();
        services.AddScoped<IProductRepositoryQuery, ProductRepositoryQuery>();
        services.AddScoped<IProductVariantRepositoryQuery, ProductVariantRepositoryQuery>();
        services.AddScoped<IOrderRepositoryQuery, OrderRepositoryQuery>();
        services.AddScoped<IOrderItemRepositoryQuery, OrderItemRepositoryQuery>();
        services.AddScoped<IAddressRepositoryQuery, AddressRepositoryQuery>();
        services.AddScoped<IProductImageRepositoryQuery, ProductImageRepositoryQuery>();
        services.AddScoped<IWarehouseRepositoryQuery, WarehouseRepositoryQuery>();
        services.AddScoped<IStockBatchRepositoryQuery, StockBatchRepositoryQuery>();
        services.AddScoped<IWishlistRepositoryQuery, WishlistRepositoryQuery>();
        services.AddScoped<IColorRepositoryQuery, ColorRepositoryQuery>();
        services.AddScoped<ISizeRepositoryQuery, SizeRepositoryQuery>();
        services.AddScoped<IMaterialRepositoryQuery, MaterialRepositoryQuery>();
        services.AddScoped<IUnitRepositoryQuery, UnitRepositoryQuery>();
        services.AddScoped<IPasswordResetTokenRepositoryQuery, PasswordResetTokenRepositoryQuery>();
        services.AddScoped<IAppSettingsRepositoryQuery, AppSettingsRepositoryQuery>();
        services.AddScoped<IVariantStorePriceRepositoryQuery, VariantStorePriceRepositoryQuery>();
        services.AddScoped<IVariantStockRepositoryQuery, VariantStockRepositoryQuery>();
        services.AddScoped<IVariantTierPriceRepositoryQuery, VariantTierPriceRepositoryQuery>();
        services.AddScoped<IVariantStockMovementRepositoryQuery, VariantStockMovementRepositoryQuery>();
        services.AddScoped<IStoreRepositoryQuery, StoreRepositoryQuery>();
        services.AddScoped<ISubCategoryRepositoryQuery, SubCategoryRepositoryQuery>();
        services.AddScoped<IBrandRepositoryQuery, BrandRepositoryQuery>();
        services.AddScoped<ITagRepositoryQuery, TagRepositoryQuery>();
        services.AddScoped<IShippingClassRepositoryQuery, ShippingClassRepositoryQuery>();
        services.AddScoped<ITaxClassRepositoryQuery, TaxClassRepositoryQuery>();
        services.AddScoped<ICollectionRepositoryQuery, CollectionRepositoryQuery>();
        services.AddScoped<ICategoryRepositoryQuery, CategoryRepositoryQuery>();
        services.AddScoped<IVariantImageRepositoryQuery, VariantImageRepositoryQuery>();
        services.AddScoped<IProductOptionRepositoryQuery, ProductOptionRepositoryQuery>();
        services.AddScoped<IProductVariantAttributeDefinitionRepositoryQuery, ProductAttributeDefinitionRepositoryQuery>();
        services.AddScoped<IProductVariantAttributeOptionRepositoryQuery, ProductVariantAttributeOptionRepositoryQuery>();
        services.AddScoped<IMfaEnrollmentDraftRepositoryQuery, MfaEnrollmentDraftRepositoryQuery>();
        services.AddScoped<IRecoveryCodeRepositoryQuery, RecoveryCodeRepositoryQuery>();
        services.AddScoped<IRecoveryCodeRepositoryCommand, RecoveryCodeRepositoryCommand>();
        services.AddScoped<IPhoneNumberRepositoryQuery, PhoneNumberRepositoryQuery>();
        services.AddScoped<IUserPermissionRepositoryQuery, UserPermissionRepositoryQuery>();
        services.AddScoped<IRoleRepositoryQuery, RoleRepositoryQuery>();

        // Repositories - Command
        services.AddScoped(typeof(IGenericRepositoryCommand<>), typeof(GenericRepositoryCommand<>));
        services.AddScoped<IUserRepositoryCommand, UserRepositoryCommand>();
        services.AddScoped<IRefreshTokenRepositoryCommand, RefreshTokenRepositoryCommand>();
        services.AddScoped<IInviteTokenRepositoryCommand, InviteTokenRepositoryCommand>();
        services.AddScoped<IProductRepositoryCommand, ProductRepositoryCommand>();
        services.AddScoped<IProductVariantRepositoryCommand, ProductVariantRepositoryCommand>();
        services.AddScoped<IOrderRepositoryCommand, OrderRepositoryCommand>();
        services.AddScoped<IOrderItemRepositoryCommand, OrderItemRepositoryCommand>();
        services.AddScoped<IAddressRepositoryCommand, AddressRepositoryCommand>();
        services.AddScoped<IProductImageRepositoryCommand, ProductImageRepositoryCommand>();
        services.AddScoped<IWarehouseRepositoryCommand, WarehouseRepositoryCommand>();
        services.AddScoped<IStockBatchRepositoryCommand, StockBatchRepositoryCommand>();
        services.AddScoped<IWishlistRepositoryCommand, WishlistRepositoryCommand>();
        services.AddScoped<IColorRepositoryCommand, ColorRepositoryCommand>();
        services.AddScoped<ISizeRepositoryCommand, SizeRepositoryCommand>();
        services.AddScoped<IMaterialRepositoryCommand, MaterialRepositoryCommand>();
        services.AddScoped<IUnitRepositoryCommand, UnitRepositoryCommand>();
        services.AddScoped<IPasswordResetTokenRepositoryCommand, PasswordResetTokenRepositoryCommand>();
        services.AddScoped<IAppSettingsRepositoryCommand, AppSettingsRepositoryCommand>();
        services.AddScoped<IProductStoreRepositoryCommand, ProductStoreRepositoryCommand>();
        services.AddScoped<IProductOptionRepositoryCommand, ProductOptionRepositoryCommand>();
        services.AddScoped<IProductOptionValueRepositoryCommand, ProductOptionValueRepositoryCommand>();
        services.AddScoped<IVariantStorePriceRepositoryCommand, VariantStorePriceRepositoryCommand>();
        services.AddScoped<IVariantStockRepositoryCommand, VariantStockRepositoryCommand>();
        services.AddScoped<IVariantTierPriceRepositoryCommand, VariantTierPriceRepositoryCommand>();
        services.AddScoped<IVariantStockMovementRepositoryCommand, VariantStockMovementRepositoryCommand>();
        services.AddScoped<IStoreRepositoryCommand, StoreRepositoryCommand>();
        services.AddScoped<ISubCategoryRepositoryCommand, SubCategoryRepositoryCommand>();
        services.AddScoped<IBrandRepositoryCommand, BrandRepositoryCommand>();
        services.AddScoped<ITagRepositoryCommand, TagRepositoryCommand>();
        services.AddScoped<IShippingClassRepositoryCommand, ShippingClassRepositoryCommand>();
        services.AddScoped<ITaxClassRepositoryCommand, TaxClassRepositoryCommand>();
        services.AddScoped<ICollectionRepositoryCommand, CollectionRepositoryCommand>();
        services.AddScoped<ICategoryRepositoryCommand, CategoryRepositoryCommand>();
        services.AddScoped<IVariantImageRepositoryCommand, VariantImageRepositoryCommand>();
        services.AddScoped<IProductOptionRepositoryCommand, ProductOptionRepositoryCommand>();
        services.AddScoped<IProductVariantAttributeDefinitionRepositoryCommand, ProductVariantAttributeDefinitionRepositoryCommand>();
        services.AddScoped<IProductVariantAttributeOptionRepositoryCommand, ProductVariantAttributeOptionRepositoryCommand>();
        services.AddScoped<IMfaEnrollmentDraftRepositoryCommand, MfaEnrollmentDraftRepositoryCommand>();
        services.AddScoped<IPhoneNumberRepositoryCommand, PhoneNumberRepositoryCommand>();
        services.AddScoped<IUserRoleAssignmentRepositoryCommand, UserRoleAssignmentRepositoryCommand>();
        services.AddScoped<IUserPermissionRepositoryCommand, UserPermissionRepositoryCommand>();
        services.AddScoped<IRoleRepositoryCommand, RoleRepositoryCommand>();
        // ILogger for UnitOfWork
        services.AddLogging();

        // Unit Of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Current User
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Identity Services
        services.AddScoped<IPermissionProvider, PermissionProvider>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IMfaService, MfaService>();
        services.AddScoped<IMfaTokenService, MfaTokenService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ITranslationService, TranslationService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAdminSeedService, AdminSeedService>();
        services.AddScoped<IHardwareInfo, HardwareInfoService>();
        services.AddScoped<ILicenseValidator, LicenseValidator>();
        services.AddScoped<ILicenseService, LicenseService>();
        // Caching
        services.AddMemoryCache();
        services.AddScoped<IMemoryCacheService, MemoryCacheService>();
        services.AddMemoryCache();
        services.AddSingleton<RsaPublicKeyProvider>();
        services.AddSingleton<LicenseSignatureVerifier>();
        services.Configure<LicenseSettings>(configuration.GetSection("License"));
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<ISlugService, SlugService>();
        services.AddScoped<ISkuService, SkuService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IRecoveryCodeService, RecoveryCodeService>();
        services.AddScoped<IMfaProvisioningService, MfaProvisioningService>();
        services.AddScoped<IPhoneNumberNormalizer, PhoneNumberNormalizer>();
        services.AddSingleton<IUniversalEncryptionService, UniversalEncryptionService>();
        services.AddScoped<IEmailSettingsProvider, EmailSettingsProvider>();

        //services.AddHostedService<MfaDraftCleanupService>();

        return services;
    }
}