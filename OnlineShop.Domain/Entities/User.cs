using OnlineShop.Domain.Enum;
using OnlineShop.Domain.Common;

namespace OnlineShop.Domain.Entities;

public class User : ISoftDelete
{
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public UserRole Role { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public UserBalance UserBalance { get; set; }
    public UserAddress UserAddress { get; set; }
    public bool IsEmailVertify { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }

    public User(string name, string email, string password, UserRole role,bool isEmailVertify)
    {
        Name = name;
        Email = email;
        Password = password;
        Role = role;
        IsEmailVertify = isEmailVertify;
    }
}