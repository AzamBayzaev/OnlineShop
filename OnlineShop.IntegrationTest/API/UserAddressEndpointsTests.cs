using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OnlieShop.IntegrationTest.Common;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enum;
using OnlineShop.Infrastucture.DataBase;
using Xunit;

namespace OnlieShop.IntegrationTest.API;

public class UserAddressEndpointsTests : IntegrationTestBase
{
    public UserAddressEndpointsTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task CreateUserAddress_ShouldReturnOk_WhenRequestIsValid()
    {
        string username;
        string? region = null;
        string? microdistrict = null;
        string? street = null;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("azam", "bajzaevazam@gmail.com", "azam_123", UserRole.Customer, false);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            username = user.Name;
        }

        var payload = new
        {
            username,
            jamoat = Jamoat.Gafurov,
            region,
            microdistrict,
            placeType = PlaceType.Office,
            street,
            buildNumber = "21",
            houseNumber = "12"
        };

        var result = await HttpClient.PostAsJsonAsync("api/useraddress/Create", payload);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UpdateUserAddress_ShouldReturnOk_WhenRequestIsValid()
    {
        string name;
        string? region = null;
        string? microdistrict = null;
        string? street = null;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("azam", "bajzaevazam@gmail.com", "azam_123", UserRole.Customer, false);

            db.Users.Add(user);

            var userAddress =
                new UserAddress(user.UserId, Jamoat.Gafurov, null, null, PlaceType.Home, null, "12", "21");

            db.UserAddresses.Add(userAddress);
            await db.SaveChangesAsync();

            name = user.Name;
        }

        var payload = new
        {
            name,
            jamoat = Jamoat.Qistaquz,
            region,
            microdistrict,
            placeType = PlaceType.Office,
            street,
            buildNumber = "123",
            houseNumber = "321"
        };

        var result = await HttpClient.PatchAsJsonAsync("api/useraddress/Update", payload);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}