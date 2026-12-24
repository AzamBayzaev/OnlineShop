using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.Helper.Interfaces;
using OnlineShop.Application.JwtToken;
using OnlineShop.Application.Product;
using OnlineShop.Application.ProductAddress;
using OnlineShop.Application.User;
using OnlineShop.Application.UserAddress;
using OnlineShop.Application.UserBalance;
using OnlineShop.Infrastucture.DataBase;
using OnlineShop.Infrastucture.DataBase.Repositories;
using OnlineShop.Infrastucture.Email;
using OnlineShop.Infrastucture.HashService;
using OnlineShop.Infrastucture.JwtToken;

namespace OnlineShop.Infrastucture;

public static class DependencyInjection
{
    public static IServiceCollection InfrastructureDi(
        this IServiceCollection builder,
        IConfiguration configuration)
    {
        builder.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString(nameof(AppDbContext)));
        });

        builder.AddScoped<IUserRepository, UserRepository>();
        builder.AddScoped<IEmailRepository, EmailRepository>();
        builder.AddScoped<IProductRepository, ProductRepository>();
        builder.AddScoped<IUserBalanceRepository, UserBalanceRepository>();
        builder.AddScoped<IUserAddressRepository, UserAddressRepository>();
        builder.AddScoped<IProductAddressRepository, ProductAddressRepository>();
        builder.AddScoped<ITokenRepository, TokenRepository>();
        
        builder.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.AddScoped<IHashService, HashService.HashService>();
        builder.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        builder.AddScoped<IAppDbContext, AppDbContext>();
        builder.AddScoped<IEmailService, EmailService>();
        builder.AddScoped<IMimeKitService, MimeKitService>();
        builder.AddScoped<IRefreshTokenGenerator,RefreshTokenGenerator>();
        builder.AddScoped<IHashTokenService, HashTokenService>();
        
        builder.Configure<EmailOption>(configuration.GetSection(EmailOption.SectionName));
        builder.Configure<JwtOption>(configuration.GetSection(JwtOption.SectionName));
        
        var jwtKey = configuration["Jwt:SecretKey"]
                     ?? throw new InvalidOperationException("Jwt:SecretKey is not configured");

        builder
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.UseSecurityTokenValidators = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtKey))
                };
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"AUTH FAILED: {context.Exception.Message}");
                        return Task.CompletedTask;
                    }
                };
            });

        builder.AddAuthorization();

        

        return builder;
    }
}