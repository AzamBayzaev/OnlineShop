using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastucture.DataBase.Configurations;

public class ProductAddressConfiguration :IEntityTypeConfiguration<ProductAddress>
{
    public void Configure(EntityTypeBuilder<ProductAddress> builder)
    {
        builder.HasKey(x => x.ProductId);
        
        builder.HasIndex(x => x.ProductId)
            .IsUnique();
        
        builder.Property(x => x.ProductmanufacturePlace)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Jamoat)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Region)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Microdistrict)
            .HasConversion<string>()
            .HasMaxLength(50);
        
        builder.Property(x => x.Street)
            .HasMaxLength(100);

        builder.Property(x => x.BuildNumber)
            .HasMaxLength(20);

        builder.Property(x => x.HouseNumber)
            .IsRequired()
            .HasMaxLength(20);
        
        builder.HasOne(x=>x.Product)
            .WithOne(x=>x.ProductAddress)
            .HasForeignKey<ProductAddress>(x=>x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}