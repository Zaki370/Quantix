using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Attributes;
using Domain.Entities.Classification;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Electronic;
using Domain.Entities.Identity;
using Domain.Entities.Industrial;
using Domain.Entities.Inventory;
using Domain.Entities.Medical;
using Domain.Entities.Safety;
using Domain.Entities.Sales;
using Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<BrandTranslation> BrandTranslations => Set<BrandTranslation>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CategoryTranslation> CategoryTranslations => Set<CategoryTranslation>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<CollectionTranslation> CollectionTranslations => Set<CollectionTranslation>();
    public DbSet<Color> Colors => Set<Color>();
    public DbSet<ColorTranslation> ColorTranslations => Set<ColorTranslation>();

    public DbSet<EncryptedAddress> EncryptedAddresses => Set<EncryptedAddress>();
    public DbSet<EncryptedBankAccount> EncryptedBankAccounts => Set<EncryptedBankAccount>();
    public DbSet<EncryptedPhoneNumber> EncryptedPhoneNumbers => Set<EncryptedPhoneNumber>();
    public DbSet<PhoneNumber> PhoneNumbers => Set<PhoneNumber>();

    public DbSet<InviteToken> InviteTokens => Set<InviteToken>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<MaterialTranslation> MaterialTranslations => Set<MaterialTranslation>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariantAttributeDefinition> ProductVariantAttributeDefinitions => Set<ProductVariantAttributeDefinition>();
    public DbSet<ProductVariantAttributeOption> ProductVariantAttributeOptions => Set<ProductVariantAttributeOption>();
    public DbSet<ProductVariantAttributeValue> ProductVariantAttributeValues => Set<ProductVariantAttributeValue>();

    public DbSet<ProductCollection> ProductCollections => Set<ProductCollection>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductImageTranslation> ProductImageTranslations => Set<ProductImageTranslation>();
    public DbSet<ProductOption> ProductOptions => Set<ProductOption>();
    public DbSet<ProductOptionTranslation> ProductOptionTranslations => Set<ProductOptionTranslation>();
    public DbSet<ProductOptionValue> ProductOptionValues => Set<ProductOptionValue>();
    public DbSet<ProductOptionValueTranslation> ProductOptionValueTranslations => Set<ProductOptionValueTranslation>();
    public DbSet<ProductSafety> ProductSafeties => Set<ProductSafety>();
    public DbSet<ProductSafetyTranslation> ProductSafetyTranslations => Set<ProductSafetyTranslation>();
    public DbSet<ProductStore> ProductStores => Set<ProductStore>();
    public DbSet<ProductStoreTranslation> ProductStoreTranslations => Set<ProductStoreTranslation>();
    public DbSet<ProductTag> ProductTags => Set<ProductTag>();
    public DbSet<ProductTranslation> ProductTranslations => Set<ProductTranslation>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductVariantTranslation> ProductVariantTranslations => Set<ProductVariantTranslation>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ShippingClass> ShippingClasses => Set<ShippingClass>();
    public DbSet<ShippingClassTranslation> ShippingClassTranslations => Set<ShippingClassTranslation>();
    public DbSet<Size> Sizes => Set<Size>();
    public DbSet<SizeTranslation> SizeTranslations => Set<SizeTranslation>();
    public DbSet<StockBatch> StockBatches => Set<StockBatch>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<StoreWarehouse> StoreWarehouses => Set<StoreWarehouse>();
    public DbSet<SubCategory> SubCategories => Set<SubCategory>();
    public DbSet<SubCategoryTranslation> SubCategoryTranslations => Set<SubCategoryTranslation>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<TagTranslation> TagTranslations => Set<TagTranslation>();
    public DbSet<TaxClass> TaxClasses => Set<TaxClass>();
    public DbSet<TaxClassTranslation> TaxClassTranslations => Set<TaxClassTranslation>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<UnitTranslation> UnitTranslations => Set<UnitTranslation>();
    public DbSet<User> Users => Set<User>();
    public DbSet<ProductVariantImage> VariantImages => Set<ProductVariantImage>();
    public DbSet<VariantStock> VariantStocks => Set<VariantStock>();
    public DbSet<VariantStorePrice> VariantStorePrices => Set<VariantStorePrice>();
    public DbSet<VariantTierPrice> VariantTierPrices => Set<VariantTierPrice>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<WarehouseTranslation> WarehouseTranslations => Set<WarehouseTranslation>();
    public DbSet<MfaEnrollmentDraft> MfaEnrollmentDrafts => Set<MfaEnrollmentDraft>();
    public DbSet<RecoveryCode> RecoveryCodes => Set<RecoveryCode>();
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<RolePermission> RolePermissions { get; set; } = null!;
    public DbSet<UserRoleAssignment> UserRoleAssignments { get; set; } = null!;
    public DbSet<UserPermission> UserPermissions { get; set; } = null!;





    // TODO: Configuration hinzufügen
    public DbSet<ProductElectronicCompatibility> ProductElectronicCompatibilities => Set<ProductElectronicCompatibility>();
    public DbSet<ProductElectronicComponent> ProductElectronicComponents => Set<ProductElectronicComponent>();
    public DbSet<ProductElectronicSpecification> ProductElectronicSpecifications => Set<ProductElectronicSpecification>();
    public DbSet<ProductElectronicSpecificationGroup> ProductElectronicSpecificationGroups => Set<ProductElectronicSpecificationGroup>();

    public DbSet<ProductIndustrialBillOfMaterials> ProductIndustrialBillOfMaterials => Set<ProductIndustrialBillOfMaterials>();
    public DbSet<ProductIndustrialCertificate> ProductIndustrialCertificates => Set<ProductIndustrialCertificate>();

    public DbSet<ProductMedicalActiveIngredient> ProductMedicalActiveIngredients => Set<ProductMedicalActiveIngredient>();
    public DbSet<ProductMedicalApproval> ProductMedicalApprovals => Set<ProductMedicalApproval>();
    public DbSet<ProductMedicalBatch> ProductMedicalBatches => Set<ProductMedicalBatch>();
    public DbSet<ProductMedicalContraindication> ProductMedicalContraindications => Set<ProductMedicalContraindication>();
    public DbSet<ProductMedicalDosageForm> ProductMedicalDosageForms => Set<ProductMedicalDosageForm>();
    public DbSet<ProductMedicalDosageInstruction> ProductMedicalDosageInstructions => Set<ProductMedicalDosageInstruction>();
    public DbSet<ProductMedicalExpiry> ProductMedicalExpiries => Set<ProductMedicalExpiry>();
    public DbSet<ProductMedicalIndication> ProductMedicalIndications => Set<ProductMedicalIndication>();
    public DbSet<ProductMedicalInteraction> ProductMedicalInteractions => Set<ProductMedicalInteraction>();
    public DbSet<ProductMedicalSideEffect> ProductMedicalSideEffects => Set<ProductMedicalSideEffect>();
    public DbSet<ProductMedicalStorageInstruction> ProductMedicalStorageInstructions => Set<ProductMedicalStorageInstruction>();
    public DbSet<ProductMedicalStrength> ProductMedicalStrengths => Set<ProductMedicalStrength>();
    public DbSet<ProductMedicalWarning> ProductMedicalWarnings => Set<ProductMedicalWarning>();

    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
    public DbSet<ProductReviewImage> ProductReviewImages => Set<ProductReviewImage>();

    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<VariantStockMovement> VariantStockMovements => Set<VariantStockMovement>();

    public DbSet<ProductSeo> ProductSeos => Set<ProductSeo>();
    public DbSet<ProductSeoTranslation> ProductSeoTranslations => Set<ProductSeoTranslation>();

    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // JSON Converter für List<string>
        var stringListConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
            v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!)!
        );

        // Product JSON Felder
        modelBuilder.Entity<ProductVariant>()
            .Property(p => p.GalleryImageUrls)
            .HasConversion(stringListConverter)
            .HasColumnType("jsonb");

        modelBuilder.Entity<ProductVariant>()
            .Property(p => p.VideoUrls)
            .HasConversion(stringListConverter)
            .HasColumnType("jsonb");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is User &&
                        (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            if (entityEntry.State == EntityState.Added)
                ((User)entityEntry.Entity).CreatedAt = DateTime.UtcNow;

            if (entityEntry.State == EntityState.Modified)
                ((User)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
