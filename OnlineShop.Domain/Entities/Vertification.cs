namespace OnlineShop.Domain.Entities;

public class Vertification
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string Code { get; set; }
    public int Attempt { get; set; }
    public DateTime? Timer { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }

    public Vertification(string email, string code)
    {
        Email = email;
        Code = code;
    }
}