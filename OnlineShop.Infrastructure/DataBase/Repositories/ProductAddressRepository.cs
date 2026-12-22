using Ardalis.Specification.EntityFrameworkCore;
using OnlineShop.Application.ProductAddress;

namespace OnlineShop.Infrastucture.DataBase.Repositories;

public class ProductAddressRepository : RepositoryBase<Domain.Entities.ProductAddress>,IProductAddressRepository
{
    private readonly AppDbContext _db;

    public ProductAddressRepository(AppDbContext db) : base(db) => _db = db;
}