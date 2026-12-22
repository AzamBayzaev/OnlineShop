using Ardalis.Specification.EntityFrameworkCore;
using OnlineShop.Application.UserAddress;

namespace OnlineShop.Infrastucture.DataBase.Repositories;

public class UserAddressRepository : RepositoryBase<Domain.Entities.UserAddress>,IUserAddressRepository
{
    private readonly AppDbContext _db;

    public UserAddressRepository(AppDbContext db) : base(db) =>  _db = db;
}