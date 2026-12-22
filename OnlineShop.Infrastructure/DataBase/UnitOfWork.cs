using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Infrastucture.DataBase;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public UnitOfWork(AppDbContext db) => _db = db;

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await  _db.SaveChangesAsync(ct);
}