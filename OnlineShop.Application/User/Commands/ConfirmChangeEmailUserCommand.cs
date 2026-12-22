using FluentValidation;
using MediatR;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Application.User.Commands;

public record ConfirmChangeEmailUserCommand(string CurrentEmail, string NewEmail, string Code) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class ConfirmChangeEmailUserValidator : AbstractValidator<ConfirmChangeEmailUserCommand>
{
    public ConfirmChangeEmailUserValidator()
    {
        RuleFor(c => c.NewEmail).EmailAddress().NotEmpty().WithMessage("Email is required");
        RuleFor(c => c.CurrentEmail).EmailAddress().NotEmpty().WithMessage("Email is required");
        RuleFor(c => c.Code).NotEmpty().WithMessage("Code is required");
    }
}

public class ConfirmChangeEmailUserCommandHandler (
        IEmailService emailService,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<ConfirmChangeEmailUserCommand,string>
{

    public async Task<string> Handle(ConfirmChangeEmailUserCommand request, CancellationToken cancellationToken)
    {
        var currentuser = await userRepository.FirstOrDefaultAsync(new GetByEmailUserSpec(request.CurrentEmail), cancellationToken);

        if(currentuser is null)
            throw new Exception("Current user not found");
        
        if (!await emailService.ConfirmCodeforChangingEmailAsync(request.NewEmail, request.Code,cancellationToken))
            return "Code is not matched";
        
        currentuser.Email = request.NewEmail;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return $"Successfully changed email {currentuser.Email}";
    }
}