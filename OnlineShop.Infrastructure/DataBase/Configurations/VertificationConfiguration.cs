using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastucture.DataBase.Configurations;

public class VertificationConfiguration : IEntityTypeConfiguration<Vertification>
{
    public void Configure(EntityTypeBuilder<Vertification> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(10);
    }
}