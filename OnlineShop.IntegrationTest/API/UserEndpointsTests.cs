using System.Net;
using OnlieShop.IntegrationTest.Common;
using Xunit;
using FluentAssertions;

namespace OnlieShop.IntegrationTest.API;

public class UserEndpointsTests : IntegrationTestBase
{
    public UserEndpointsTests(CustomWebApplicationFactory factory) : base(factory){}

    [Fact]
    public async Task GetAllUsers_ShouldReturnOk_WhenRequestIsValid()
    {
        var result = await HttpClient.GetAsync("/User/GetAllUsers?PageNumber=1&PageSize=10");
        
        if (result.StatusCode == HttpStatusCode.BadRequest)
        {
            var errorDetails = await result.Content.ReadAsStringAsync();
            throw new Exception($"API вернул BadRequest (400). Ошибка от сервера: {errorDetails}");
        }
        
        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}