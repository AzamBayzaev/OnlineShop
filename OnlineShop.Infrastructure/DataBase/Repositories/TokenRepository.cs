using Ardalis.Specification.EntityFrameworkCore;
using OnlineShop.Application.JwtToken;

namespace OnlineShop.Infrastucture.DataBase.Repositories;

public class TokenRepository : RepositoryBase<Domain.Entities.Token>, ITokenRepository
{
    private readonly AppDbContext _db;
    public TokenRepository(AppDbContext db) : base(db) => _db = db;
}