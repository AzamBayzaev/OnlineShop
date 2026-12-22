namespace OnlineShop.Application.UserBalance.Dtos;

public class UserBalanceDto
{
    public UserBalanceDto(int userId, string userName, decimal balance)
    {
        UserId = userId;
        UserName = userName;
        Balance = balance;
    }

    public int UserId { get; set; }
    public string UserName { get; set; } = null!;
    public decimal Balance { get; private set; }
}