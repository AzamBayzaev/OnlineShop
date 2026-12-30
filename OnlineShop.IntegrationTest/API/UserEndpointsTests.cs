using System.Net;
using System.Net.Http.Json;
using OnlieShop.IntegrationTest.Common;
using Xunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enum;
using OnlineShop.Infrastucture.DataBase;

namespace OnlieShop.IntegrationTest.API;

public class UserEndpointsTests : IntegrationTestBase
{
    public UserEndpointsTests(CustomWebApplicationFactory factory) : base(factory) {}

    [Fact]
    public async Task GetAllUsers_ShouldReturnOk_WhenRequestIsValid()
    {
        var result = await HttpClient.GetAsync("/User/GetAllUsers?PageNumber=1&PageSize=10");

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetByIdUser_ShouldReturnOk_WhenRequestIsValid()
    {
        long generatedId;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("Azam", "Bajzaevazam@gmail.com", "Azam_2009", UserRole.Customer, false);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            generatedId = user.UserId;
        }

        var result = await HttpClient.GetAsync($"/User/GetUserById?Userid={generatedId}");

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetUserByName_ShouldReturnOk_WhenRequestIsValid()
    {
        string username;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("Azam", "Bajzaevazam@gmail.com", "Azam_2009", UserRole.Customer, false);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            username = user.Name;
        }

        var result = await HttpClient.GetAsync($"/User/GetUserByName?Name={username}");

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetUserByRole_ShouldReturnOk_WhenRequestIsValid()
    {
        UserRole role;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("Azam", "Bajzaevazam@gmail.com", "Azam_2009", UserRole.Customer, false);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            role = user.Role;
        }

        var result = await HttpClient.GetAsync($"/User/GetUserByRole?Role={role}");

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetUserProduct_ShouldReturnOk_WhenRequestIsValid()
    {
        string username;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("Azam", "Bajzaevazam@gmail.com", "Azam_2009", UserRole.Customer, false);

            db.Users.Add(user);
            await db.SaveChangesAsync();

            username = user.Name;
        }

        var result = await HttpClient.GetAsync($"/User/GetUserProducts?Name={Uri.EscapeDataString(username)}");

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RegisterUser_ShouldReturnOk_WhenRequestIsValid()
    {
        var request = new
        {
            name = "Azam",
            email = "bajzaevazam@gmail.com",
            password = "Password_123",
            userRole = UserRole.Customer
        };

        var result = await HttpClient.PostAsJsonAsync("/User/Register", request);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task VerifyUser_ShouldReturnOk_WhenRequestIsValid()
    {
        const string email = "bajzaevazam@gmail.com";
        const string code = "123456";

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var vertification = new Vertification(email, code);

            var user = new User("Azam", email, code, UserRole.Customer, false);

            db.Users.Add(user);
            db.Vertifications.Add(vertification);

            await db.SaveChangesAsync();
        }

        var request = new { email, code };

        var result = await HttpClient.PostAsJsonAsync("/User/Verify", request);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ResetVerifyEmail_ShouldReturnOk_WhenRequestIsValid()
    {
        const string email = "bajzaevazam@gmail.com";

        var request = new { email };

        var result = await HttpClient.PostAsJsonAsync("/User/ResetVerifyEmail", request);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteUser_ShouldReturnOk_WhenRequestIsValid()
    {
        const string name = "Azam";
        const string password = "Password_123";

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashService = scope.ServiceProvider.GetRequiredService<IHashService>();

            var passwordHash = hashService.HashPassword(password);
            var user = new User(name, "bajzaevazam@gmail.com", passwordHash, UserRole.Customer, false);

            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        var payload = new { Name = name, Password = password };

        var result = await HttpClient.DeleteAsJsonAsync("/User/Delete", payload);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ChangeUserName_ShouldReturnOk_WhenRequestIsValid()
    {
        const string currentName = "Umar";
        const string newName = "Azam";
        const string password = "Password_123";

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashService = scope.ServiceProvider.GetRequiredService<IHashService>();

            var passwordHash = hashService.HashPassword(password);

            var user = new User(currentName, "bajzaevazam@gmail.com", passwordHash, UserRole.Customer, true);

            db.Users.Add(user);

            var userbalance = new UserBalance(user.UserId, user.Name);

            db.UserBalances.Add(userbalance);
            await db.SaveChangesAsync();
        }

        var payload = new
        {
            CurrentName = currentName,
            NewName = newName,
            Password = password
        };

        var result = await HttpClient.PatchAsJsonAsync("/User/ChangeUserName", payload);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ChangeUserRole_ShouldReturnOk_WhenRequestIsValid()
    {
        const string name = "Umar";
        const string password = "Password_123";
        const UserRole role = UserRole.Customer;

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hashService = scope.ServiceProvider.GetRequiredService<IHashService>();

            var passwordHash = hashService.HashPassword(password);
            var user = new User(name, "bajzaevazam@gmail.com", passwordHash, UserRole.Seller, true);

            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        var request = new
        {
            Name = name,
            Password = password,
            Role = role
        };

        var result = await HttpClient.PatchAsJsonAsync("/User/ChangeUserRole", request);
        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ChangeUserEmail_ShouldReturnOk_WhenRequestIsValid()
    {
        const string currentEmail = "bajzaevazam@gmail.com";
        const string newEmail = "bayzaevazam1805@gmail.com";

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("Azam", currentEmail, "Alex_1805", UserRole.Seller, true);

            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        var payload = new
        {
            CurrentEmail = currentEmail,
            NewEmail = newEmail
        };

        var result = await HttpClient.PostAsJsonAsync("/User/ChangeEmail", payload);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ConfirmChangeEmail_ShouldReturnOk_WhenRequestIsValid()
    {
        const string currentEmail = "bajzaevazam@gmail.com";
        const string newEmail = "bayzaevazam1805@gmail.com";
        const string code = "123456";

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var user = new User("azam", currentEmail, "Alex_1805", UserRole.Seller, true);
            db.Users.Add(user);

            var verify = new Vertification(newEmail, code);
            db.Vertifications.Add(verify);

            await db.SaveChangesAsync();
        }

        var payload = new
        {
            CurrentEmail = currentEmail,
            NewEmail = newEmail,
            Code = code
        };

        var result = await HttpClient.PatchAsJsonAsync("/User/ConfirmChangeEmail", payload);

        await result.ThrowIfBadRequestAsync();

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}