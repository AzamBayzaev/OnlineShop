using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User.Specifications;

namespace OnlineShop.Application.User.Commands;

public record ChangeEmailUserCommand(string CurrentEmail, string NewEmail) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class ChangeEmailUserValidator : AbstractValidator<ChangeEmailUserCommand>
{
    public ChangeEmailUserValidator()
    {
        RuleFor(c => c.CurrentEmail).EmailAddress().NotEmpty().WithMessage("Email is required");
        RuleFor(c => c.NewEmail).EmailAddress().NotEmpty().WithMessage("Email is required");
    }
    
}

public class ChangeEmailUserCommandHandler(
    IUserRepository userRepository,
    IEmailService emailService) : IRequestHandler<ChangeEmailUserCommand, string>
{

    public async Task<string> Handle(ChangeEmailUserCommand request, CancellationToken cancellationToken)
    {
        var currentuser = await userRepository.FirstOrDefaultAsync(new GetByEmailUserSpec(request.CurrentEmail),cancellationToken);
        
        if (currentuser == null)
            throw new Exception("Email not found");
        
        if(!currentuser.IsEmailVertify)
            throw new Exception("Your CurrentEmail not verified");

        if (await userRepository.AnyAsync(new GetByEmailUserSpec(request.NewEmail), cancellationToken)) 
            throw new Exception($"This Email {request.NewEmail} is already in use");

        await emailService.SendConfirmationEmailAsync(request.NewEmail, cancellationToken);
            
        return $"send code to the your email {request.NewEmail} vertify your email for chaning your email";
    }
}