using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OnlineShop.Infrastucture.DataBase.Configurations;

public class TokenConfiguration :IEntityTypeConfiguration<Domain.Entities.Token>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Token> builder)
    {
     
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.HashToken);
        
        builder.Property(x => x.UserId)
            .IsRequired();
        
        builder.Property(x => x.HashToken)
            .IsRequired();
        
    }
}