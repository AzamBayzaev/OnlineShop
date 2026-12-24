using System.Security.Cryptography;
using System.Text;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Infrastucture.HashService;

public class HashTokenService : IHashTokenService
{
    public string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hashBytes = SHA256.HashData(bytes);
        return Convert.ToBase64String(hashBytes);
    }
}