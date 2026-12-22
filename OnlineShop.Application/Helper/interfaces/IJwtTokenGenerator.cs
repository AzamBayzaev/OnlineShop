using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.Helper.interfaces;

public interface IJwtTokenGenerator
{
    string GenerateJwtToken(int userid,UserRole role);
}