using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastucture.DataBase.Configurations;

public class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> builder)
    {
        builder.HasKey(x => x.UserId);

        builder.HasIndex(x=>x.UserId)
            .IsUnique();
        
        builder.Property(x => x.PlaceType)
            .IsRequired()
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

        builder.HasOne(x => x.User)
            .WithOne(x => x.UserAddress)
            .HasForeignKey<UserAddress>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}