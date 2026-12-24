namespace OnlineShop.Application.Helper.interfaces;

public interface IRefreshTokenService
{
    Task<bool> GenerateRefreshToken(string token,CancellationToken cancellationToken);
}