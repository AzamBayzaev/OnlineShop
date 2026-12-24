using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Infrastucture.JwtToken;

public class RefreshTokenGenerator : IRefreshTokenGenerator
{
    public string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(32);
        return Base64UrlEncoder.Encode(randomBytes);
    }
}