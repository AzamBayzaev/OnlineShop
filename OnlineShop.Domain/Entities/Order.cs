namespace OnlineShop.Domain.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int SellerId { get; set; }
    public int ProductId { get; set; }
    public UserAddress UserAddress { get; set; }
    public ProductAddress ProductAddress { get; set; }
}