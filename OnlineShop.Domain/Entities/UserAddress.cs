using OnlineShop.Domain.Enum;

namespace OnlineShop.Domain.Entities;

public class UserAddress
{
    public int  UserId { get; set; }
    public User User { get; set; }
    
    public Jamoat? Jamoat { get; set; }
    public Region? Region { get; set; }
    public Microdistrict? Microdistrict { get; set; }
    
    public PlaceType PlaceType { get; set; }
    public string? Street { get; set; }
    public string? BuildNumber { get; set; } 
    public string HouseNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    public UserAddress(
        int userId,
        Jamoat? jamoat,
        Region? region,
        Microdistrict? microdistrict,
        PlaceType placeType,
        string? street,
        string? buildNumber,
        string houseNumber)
    {
        UserId = userId;
        HouseNumber = houseNumber;
        PlaceType = placeType;
        
        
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