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

public class UserBalanceEndpointsTests : IntegrationTestBase
{
    public UserBalanceEndpointsTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task CreateUserBalance_ShouldReturnOk_WhenRequestIsValid()
    {
        const string userName = "azam";
        const string password = "azam";
        
        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashService = scope.ServiceProvider.GetRequiredService<IHashService>();

            var passwordHash = hashService.HashPassword(password);
            var user = new User(userName,"bajzaevazam@gmail.com", passwordHash, UserRole.Customer, false);

            db.Users.Add(user);

            var userbalance = new UserBalance(user.UserId, user.Name);
            db.UserBalances.Add(userbalance);
            
            await db.SaveChangesAsync();
        }

        var payload = new
        {
            userName,
            password,
            balance = 100
        };
        
        var result = await HttpClient.PostAsJsonAsync("api/UserBalance/AddUserBalance", payload);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetUserBalance_ShouldReturnOk_WhenRequestIsValid()
    {
        const string userName = "azam";
        const string password = "azam";
        
        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashService = scope.ServiceProvider.GetRequiredService<IHashService>();

            var passwordHash = hashService.HashPassword(password);
            var user = new User(userName,"bajzaevazam@gmail.com", passwordHash, UserRole.Customer, false);

            db.Users.Add(user);

            var userbalance = new UserBalance(user.UserId, user.Name);
            db.UserBalances.Add(userbalance);
            
            await db.SaveChangesAsync();
        }

        var payload = new
        {
            userName,
            password
        };
        
        var request = new HttpRequestMessage(HttpMethod.Get, "api/UserBalance/GetUserBalance")
        {
            Content = JsonContent.Create(payload)
        };

        var result = await HttpClient.SendAsync(request);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
        
    }
}