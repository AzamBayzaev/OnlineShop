using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User.Specifications;

namespace OnlineShop.Application.User.Commands;

public record ResetVerifyEmailCommand(string Email) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class ResetVerifyEmailCommandValidator : AbstractValidator<ResetVerifyEmailCommand>
{
    public  ResetVerifyEmailCommandValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress()
            .NotEmpty().WithMessage("Email should not be empty")
            .EmailAddress().WithMessage("Email is not valid");
    }
}

public class ResetVerifyEmailCommandHandler(
    IEmailService service,
    IUserRepository userRepository) : IRequestHandler<ResetVerifyEmailCommand,string>
{
    public async Task<string> Handle(ResetVerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByEmailUserSpec(request.Email));
        
        if(user is null)
            return $"user with such {request.Email} email dose not exist,Please register again.";

        if(user.IsEmailVertify)
            return "Email is already verified";
        
        await service.SendResetPasswordEmailAsync(request.Email, cancellationToken);
        
        return "Reset password email sent successfully";
    }
}