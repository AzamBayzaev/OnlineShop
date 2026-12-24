using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastucture.DataBase;

public class AppDbContext : DbContext,IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

    public DbSet<User> Users { get; set; }
    public DbSet<Vertification>  Vertifications { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<UserBalance> UserBalances { get; set; }
    public DbSet<UserAddress>  UserAddresses { get; set; }
    public DbSet<ProductAddress>   ProductAddresses { get; set; }
    public DbSet<Token> Tokens { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<User>())
        {
            if(entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
            
            if(entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt =  DateTime.UtcNow;
            
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = DateTime.UtcNow;
            }
        }
        
        foreach (var entry in ChangeTracker.Entries<Product>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
        
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = DateTime.UtcNow;
            }
        }
        
        foreach (var entry in ChangeTracker.Entries<Vertification>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.ExpiresAt =  DateTime.UtcNow + TimeSpan.FromMinutes(7);
            }
        }

        foreach (var entry in ChangeTracker.Entries<UserBalance>())
        {
            if(entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
            
            if(entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt =  DateTime.UtcNow;
            
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.DeletedAt =  DateTime.UtcNow;
            }
        }
        
        foreach (var entry in ChangeTracker.Entries<UserAddress>())
        {
            if(entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
            
            if(entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt =  DateTime.UtcNow;
            
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.DeletedAt =  DateTime.UtcNow;
            }
        }
        
        foreach (var entry in ChangeTracker.Entries<ProductAddress>())
        {
            if(entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
            
            if(entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt =  DateTime.UtcNow;
            
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.DeletedAt =  DateTime.UtcNow;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Token>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;

            if (entry.State == EntityState.Modified)
                entry.Entity.UpdateAt = DateTime.UtcNow;
        }
        
        return await base.SaveChangesAsync(cancellationToken);
    }
}