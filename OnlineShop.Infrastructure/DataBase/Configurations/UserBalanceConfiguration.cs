using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastucture.DataBase.Configurations;

public class UserBalanceConfiguration : IEntityTypeConfiguration<UserBalance>
{
    public void Configure(EntityTypeBuilder<UserBalance> builder)
    {
        builder.ToTable("UserBalance");

        builder.HasKey(x => x.UserId);

        builder.Property(x => x.UserName)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.Balance)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.User)
            .WithOne(x => x.UserBalance)
            .HasForeignKey<UserBalance>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}