using Ardalis.Specification.EntityFrameworkCore;
using OnlineShop.Domain.Entities;
using OnlineShop.Application.Helper.Interfaces;

namespace OnlineShop.Infrastucture.DataBase.Repositories;

public class EmailRepository : RepositoryBase<Vertification>, IEmailRepository
{
    private readonly AppDbContext _db;
    
    public EmailRepository(AppDbContext db) : base(db) => _db = db;
}