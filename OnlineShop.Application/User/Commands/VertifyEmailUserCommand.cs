using FluentValidation;
using MediatR;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.UserBalance;

namespace OnlineShop.Application.User.Commands;

public record VerifyEmailCommand(string Email, string Code) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>
{
    public VerifyEmailCommandValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress()
            .NotEmpty().WithMessage("Email should not be empty")
            .EmailAddress().WithMessage("Email is not valid");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code should not be empty")
            .Length(6).WithMessage("Code must be 6 digits");
    }
}

public class VerifyEmailCommandHandler(
    IEmailService service,
    IUserRepository userRepository,
    IJwtTokenGenerator jwtTokenGenerator,
    IUserBalanceRepository userBalanceRepository) : IRequestHandler<VerifyEmailCommand, string>
{
    public async Task<string> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByEmailUserSpec(request.Email));
        
        if(user is null)
            throw new Exception("user with such email dose not exist");

        if(user.IsEmailVertify)
            return "Email is already verified";
        
        if (!await service.ConfirmEmailAsync(request.Email, request.Code, cancellationToken))
            return "Code is not match";
        
        user.IsEmailVertify = true;
        await userRepository.UpdateAsync(user);

        var userbalance = new Domain.Entities.UserBalance(user.UserId, user.Name);
        await userBalanceRepository.AddAsync(userbalance);
        
        return $"your token: {jwtTokenGenerator.GenerateJwtToken(user.UserId, user.Role)}";
    }
}