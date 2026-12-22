using Ardalis.Specification.EntityFrameworkCore;
using OnlineShop.Application.User;
using OnlineShop.Domain.Entities;
    
namespace OnlineShop.Infrastucture.DataBase.Repositories;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db) : base(db) => _db = db;
}