using OnlineShop.Domain.Enum;

namespace OnlineShop.Domain.Entities;

public class ProductAddress
{
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public Jamoat? Jamoat { get; set; }
    public Region? Region { get; set; }
    public Microdistrict? Microdistrict { get; set; }
    
    public ProductmanufacturePlace ProductmanufacturePlace { get; set; }
    
    public string? Street { get; set; }
    public string? BuildNumber { get; set; } 
    public string HouseNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    
    public ProductAddress(
        int productId,
        Jamoat? jamoat,
        Region? region,
        Microdistrict? microdistrict,
        ProductmanufacturePlace productmanufacturePlace,
        string? street,
        string? buildNumber,
        string houseNumber)
    {
        ProductId = productId;
        HouseNumber = houseNumber;
        ProductmanufacturePlace = productmanufacturePlace;
        
        
        if(jamoat.HasValue)
            Jamoat = jamoat;
        
        if(region.HasValue) 
            Region = region;
        
        if(microdistrict.HasValue)
            Microdistrict = microdistrict;
        
        if(!string.IsNullOrWhiteSpace(street))
            Street = street;
        
        if(!string.IsNullOrWhiteSpace(buildNumber))
            BuildNumber = buildNumber;
    }
}