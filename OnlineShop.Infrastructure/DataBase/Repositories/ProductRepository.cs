using Ardalis.Specification.EntityFrameworkCore;
using OnlineShop.Application.Product;

namespace OnlineShop.Infrastucture.DataBase.Repositories;

public class ProductRepository : RepositoryBase<Domain.Entities.Product>,IProductRepository
{
    private readonly AppDbContext _db;
    
    public ProductRepository(AppDbContext db) : base(db) => _db = db;
}