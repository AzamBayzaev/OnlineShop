using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.Helper.Specifications;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;

namespace OnlineShop.Application.JwtToken.Commands;

public record RefreshTokenCommand(string Name,string Password,string Token) :IRequest<string>;

// ReSharper disable once UnusedType.Global
public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x=>x.Name).NotEmpty().NotNull().WithMessage("Name is required")
            .MaximumLength(30).WithMessage("Name cannot exceed 128 characters");
        
        RuleFor(x=>x.Password).NotEmpty().NotNull().WithMessage("Password is required")
            .MaximumLength(255).WithMessage("Password cannot exceed 30 characters");

        RuleFor(x => x.Token).NotEmpty().NotNull().WithMessage("Token is required");
    }
}

public class RefreshTokenCommandHandler( 
    ITokenRepository tokenRepository,
    IHashTokenService hashTokenService,
    IHashService hashService,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IRefreshTokenGenerator refreshTokenGenerator,
    IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<RefreshTokenCommand, string>
{
    public async Task<string> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.Name), cancellationToken);
        
        if (user is null)
            throw new Exception($"User {request.Name} not found");

        if (!hashService.VerifyPassword(request.Password, user.Password))
            throw new Exception("Invalid password");
        
        var incomingHash = hashTokenService.HashToken(request.Token);

        var tokenEntity = await tokenRepository.FirstOrDefaultAsync(new GetByHashTokenSpec(incomingHash), cancellationToken);
        
        if (tokenEntity is null)
            throw new Exception("Current token doesn't exist");

        if (user.UserId != tokenEntity.UserId)
            throw new Exception("its not your token");
        
        if (DateTime.UtcNow >= tokenEntity.ExpiresAt)
            throw new Exception("Refresh token has expired. Please log in again.");
        
        var refreshtoken = refreshTokenGenerator.GenerateRefreshToken();
        tokenEntity.HashToken = hashTokenService.HashToken(refreshtoken);
        tokenEntity.ExpiresAt = DateTime.UtcNow + TimeSpan.FromDays(20);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var token = jwtTokenGenerator.GenerateJwtToken(user.UserId, user.Role);
        
        return $"your token has been refreshed: \nyour access token: {token} + \nyour refresh token: {refreshtoken}";
    }
}