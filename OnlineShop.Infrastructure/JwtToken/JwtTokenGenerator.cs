using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using OnlineShop.Domain.Enum;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Infrastucture.JwtToken;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtOption _jwtOption;

    public JwtTokenGenerator(IOptions<JwtOption> jwtOption)
        => _jwtOption = jwtOption.Value;

    public string GenerateJwtToken(int userid, UserRole role)
    {
        var claim = new []
        {
            new Claim(ClaimTypes.NameIdentifier, userid.ToString()),
            new Claim(ClaimTypes.Role, role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOption.SecretKey));
        var signingcredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken
        (
            issuer: _jwtOption.Issuer,
            audience: _jwtOption.Audience,
            claims: claim,
            expires: DateTime.UtcNow.AddMinutes(_jwtOption.ExpirationMinutes),
            signingCredentials: signingcredentials
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}