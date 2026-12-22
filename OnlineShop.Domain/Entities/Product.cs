using OnlineShop.Domain.Common;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Domain.Entities;

public class Product : ISoftDelete
{
    public int ProductId { get; set; }
    public string Name { get; set; }
    public ProductCategory  Category { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public bool IsByWeight {get; set;}
    public int? Quantity { get; set; }
    public decimal? Weight { get; set; }
    public int UserId { get; set; }
    public ProductAddress ProductAddress { get; set; }
    public bool  IsDeleted { get; set; }
    public User User { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    
    private Product() {}
    
    public Product(
        string name,
        ProductCategory category,
        string description,
        decimal price,
        bool isByWeight,
        int? quantity,
        decimal? weight,
        int userId)
    {
        Name = name;
        Description = description;
        Price = price;
        IsByWeight = isByWeight;
        Category = category;
        UserId = userId;
        
        if(!isByWeight)
            Quantity = quantity;

        if (isByWeight)
            Weight = weight;
        
    }
    
}