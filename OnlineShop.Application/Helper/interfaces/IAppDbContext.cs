using Microsoft.EntityFrameworkCore;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Helper.interfaces;

public interface IAppDbContext
{
    DbSet<Domain.Entities.User> Users  { get; set; }
    DbSet<Vertification>  Vertifications { get; set; }
    DbSet<Domain.Entities.Product>  Products { get; set; }
    DbSet<Domain.Entities.UserBalance>   UserBalances { get; set; }
    DbSet<Domain.Entities.UserAddress>   UserAddresses { get; set; }
    DbSet<Domain.Entities.ProductAddress>   ProductAddresses { get; set; }
    DbSet<Token> Tokens { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}