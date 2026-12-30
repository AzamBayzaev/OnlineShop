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

public class ProductEndpointsTests : IntegrationTestBase
{
    public ProductEndpointsTests(CustomWebApplicationFactory factory) : base(factory) {}

    [Fact]
    public async Task SearchProducts_ShouldReturnOk_WhenRequestIsValid()
    {
        const string search = "Apple";

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            var product = new Product(search,ProductCategory.Clothing,"asasas",12,true,null,10,1);
            
            db.Products.Add(product);
            await db.SaveChangesAsync();
        }

        var result = await HttpClient.GetAsync($"/Product/SearchProducts?Search={Uri.EscapeDataString(search)}&Category=1&MinPrice=10&MaxPrice=100&IsByWeight=false&Sort=0&PageNumber=1&PageSize=10");

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateProduct_ShouldReturnOk_WhenRequestIsValid()
    {
        const string userName = "azam";
        const string password = "azam";
        int? quantity = null;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashservice = scope.ServiceProvider.GetRequiredService<IHashService>();

            var hashed = hashservice.HashPassword(password);
            var user = new User(userName,"bajzaevazam@gmail.com",hashed,UserRole.Seller,true);
            
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }
        
        var payload = new
        {
            productName = "Apple",
            category = ProductCategory.Clothing,
            description = "good apple",
            price = 10,
            isByWeight = true,
            quantity,
            weight = 10,
            userName = "azam",
            password = "azam"
        };
        
        var result = await HttpClient.PostAsJsonAsync("/Product/Create", payload);
        await result.ThrowIfBadRequestAsync();
        
        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
    
    [Fact]
    public async Task UpdateProduct_ShouldReturnOk_WhenRequestIsValid()
    {
        const string userName = "azam";
        const string password = "azam";
        int? quantity = null;
        int productId;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashservice = scope.ServiceProvider.GetRequiredService<IHashService>();

            var hashed = hashservice.HashPassword(password);
            var user = new User(userName, "bajzaevazam@gmail.com", hashed, UserRole.Seller, true);

            db.Users.Add(user);

            var product = new Product("Apple", ProductCategory.Groceries, "asasas", 12, true, null, 10, user.UserId);

            db.Products.Add(product);
            await db.SaveChangesAsync();

            productId = product.ProductId;
        }

        var payload = new
        {
            productId,
            productName = "Banana",
            category = ProductCategory.Groceries,
            description = "good apple",
            price = 10,
            isByWeight = true,
            quantity,
            weight = 11,
            userName,
            password
        };

        var result = await HttpClient.PatchAsJsonAsync("/Product/Update", payload);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteProduct_ShouldReturnOk_WhenRequestIsValid()
    {
        const string userName = "azam";
        const string password = "azam";
        
        int productId;
        
        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashservice = scope.ServiceProvider.GetRequiredService<IHashService>();

            var hashed = hashservice.HashPassword(password);
            var user = new User(userName, "bajzaevazam@gmail.com", hashed, UserRole.Seller, true);

            db.Users.Add(user);

            var product = new Product("Apple", ProductCategory.Groceries, "asasas", 12, true, null, 10, user.UserId);

            db.Products.Add(product);
            await db.SaveChangesAsync();

            productId = product.ProductId;
        }

        var payload = new
        {
            productId,
            username = userName,
            password
        };
        
        var result = await HttpClient.DeleteAsJsonAsync("/Product/Delete",payload);

        await result.ThrowIfBadRequestAsync();
        
        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}