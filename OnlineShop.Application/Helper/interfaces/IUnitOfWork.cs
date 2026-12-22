namespace OnlineShop.Application.Helper.interfaces;

public interface IUnitOfWork
{
   Task<int> SaveChangesAsync(CancellationToken ct = default);
}