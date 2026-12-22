using Ardalis.Specification.EntityFrameworkCore;
using OnlineShop.Application;
using OnlineShop.Application.UserBalance;

namespace OnlineShop.Infrastucture.DataBase.Repositories;

public class UserBalanceRepository : RepositoryBase<Domain.Entities.UserBalance>, IUserBalanceRepository
{
    private readonly AppDbContext _db;

    public UserBalanceRepository(AppDbContext db) : base(db) => _db = db;
}