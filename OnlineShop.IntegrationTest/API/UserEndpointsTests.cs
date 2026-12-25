using OnlieShop.IntegrationTest.Common;
using Xunit;

namespace OnlieShop.IntegrationTest.API;

public class UserEndpointsTests : IntegrationTestBase, IClassFixture<CustomWebApplicationFactory>
{
    public UserEndpointsTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }
}