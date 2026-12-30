using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OnlieShop.IntegrationTest.Common;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enum;
using OnlineShop.Infrastucture.DataBase;
using Xunit;

namespace OnlieShop.IntegrationTest.API;

public class TokenEndpointsTests: IntegrationTestBase
{
    public TokenEndpointsTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task RefreshToken_ShouldReturnOk_WhenRequestIsValid()
    {
        const string name = "Azam";
        const string password = "Azam";
        const string token = "azasaskoskqksqosqksq";

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashService = scope.ServiceProvider.GetRequiredService<IHashService>();
            var hash = scope.ServiceProvider.GetRequiredService<IHashTokenService>();

            var hashpassword = hashService.HashPassword(password);
            
            var user = new User(name,"bajzaevazam@gmail.com",hashpassword,UserRole.Customer,true);
            await  db.Users.AddAsync(user);
            
            var hashtoken = hash.HashToken(token);
            var tokenentity = new Token(user.UserId,user,hashtoken,DateTime.UtcNow + TimeSpan.FromDays(10));
            
            await db.Tokens.AddAsync(tokenentity);
            await db.SaveChangesAsync();
        }

        var payload = new
        {
            name,
            password,
            token
        };
        
        var result = await HttpClient.PostAsJsonAsync("api/Token/refresh", payload);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}