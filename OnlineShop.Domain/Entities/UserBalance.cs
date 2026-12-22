namespace OnlineShop.Domain.Entities;

public class UserBalance
{
    public int UserId { get; set; }
    public string UserName { get; set; } = null!;
    public User User { get; set; } = null!;
    public decimal Balance { get; private set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime DeletedAt { get; set; }
    private UserBalance() { }

    public UserBalance(int userId, string userName)
    {
        UserId = userId;
        UserName = userName;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("The replenishment amount must be greater than zero.");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("The withdrawal amount must be greater than zero.");

        if (Balance < amount)
            throw new InvalidOperationException("Insufficient funds on balance.");

        Balance -= amount;
    }
}