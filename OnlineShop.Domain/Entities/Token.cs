namespace OnlineShop.Domain.Entities;

public class Token
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public string HashToken { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
    public  DateTime ExpiresAt { get; set; }
    public Token(int userId, User user, string hashToken,DateTime expiresAt)
    {
        UserId = userId;
        HashToken = hashToken;
        User = user;
        ExpiresAt = expiresAt;
    }
    private Token() { }
}