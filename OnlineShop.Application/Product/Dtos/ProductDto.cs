using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.Product.Dtos;

public class ProductDto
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
    public DateTime CreatedAt { get; set; }
    
    public ProductDto(
        int productId, 
        string name, 
        ProductCategory category,
        string description, 
        decimal price,
        bool isByWeight, 
        int? quantity, 
        decimal? weight, 
        int userId,
        DateTime createdAt)
    {
        ProductId = productId;
        Name = name;
        Category = category;
        Description = description;
        Price = price;
        IsByWeight = isByWeight;
        Quantity = quantity;
        Weight = weight;
        UserId = userId;
        CreatedAt = createdAt;
    }
}