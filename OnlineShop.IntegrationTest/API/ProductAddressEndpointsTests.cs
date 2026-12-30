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

public class ProductAddressEndpointsTests: IntegrationTestBase
{
    public ProductAddressEndpointsTests(CustomWebApplicationFactory factory) : base(factory) {}

    [Fact]
    public async Task CreateProductAddress_ShouldReturnOk_WhenRequestIsValid()
    {
        int productid;
        string? region = null;
        string? microdistrict = null;
        string? street = null;
        
        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            var product = new Product("Apple",ProductCategory.Clothing,"asasas",12,true,null,10,1);
            
            db.Products.Add(product);
            await db.SaveChangesAsync();
            
            productid = product.ProductId;
        }

        var payload = new
        {
            productid,
            jamoat = Jamoat.Gafurov,
            region,
            microdistrict,
            productmanufacturePlace = ProductmanufacturePlace.Factory,
            street,
            buildNumber = "21",
            houseNumber = "12"
        };
        
        var result = await HttpClient.PostAsJsonAsync("api/productaddress/Create", payload);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);

    }

    [Fact]
    public async Task UpdateProductAddress_ShouldReturnOk_WhenRequestIsValid()
    {
        int productid;
        string? jamoat = null;
        string? microdistrict = null;
        string? street = null;
        
        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            var product = new Product("Apple",ProductCategory.Clothing,"asasas",12,true,null,10,1);
            
            db.Products.Add(product);

            var productaddress = new ProductAddress(product.ProductId, Jamoat.Gafurov, null, null,
                ProductmanufacturePlace.Bakery,null, "12", "21");
            await db.SaveChangesAsync();
            
            db.ProductAddresses.Add(productaddress);
            
            await db.SaveChangesAsync();
            
            productid = product.ProductId;
        }
        
        var payload = new
        {
            productid,
            jamoat,
            region = Region.Gulbahor,
            microdistrict,
            productmanufacturePlace = ProductmanufacturePlace.Factory,
            street,
            buildNumber = "21",
            houseNumber = "12"
        };
        
        var result = await HttpClient.PatchAsJsonAsync("api/productaddress/Update", payload);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
    
}