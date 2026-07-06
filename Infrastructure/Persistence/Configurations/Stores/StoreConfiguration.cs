using Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Stores;

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("Stores");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Code)
            .HasMaxLength(50);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Code);
        builder.HasIndex(x => x.IsActive);

        // ProductStores
        builder.HasMany(x => x.ProductStores)
            .WithOne(ps => ps.Store)
            .HasForeignKey(ps => ps.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        // StoreWarehouses
        builder.HasMany(x => x.StoreWarehouses)
            .WithOne(sw => sw.Store)
            .HasForeignKey(sw => sw.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        // VariantStorePrices
        builder.HasMany(x => x.VariantStorePrices)
            .WithOne(vsp => vsp.Store)
            .HasForeignKey(vsp => vsp.StoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

