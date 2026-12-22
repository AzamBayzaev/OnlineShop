using FluentValidation;
using MediatR;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Domain.Enum;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Application.User.Commands;

public record RegisterUserCommand(string Name, string Email, string Password, UserRole UserRole) : IRequest<string?>;

// ReSharper disable once UnusedType.Global
public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Name should not be empty");
        RuleFor(x => x.Email).EmailAddress().NotNull().NotEmpty().WithMessage("Email should not be empty");
        RuleFor(x => x.Password).NotNull().NotEmpty().WithMessage("Password should not be empty");
        RuleFor(x => x.UserRole).IsInEnum().WithMessage("Invalid role. Allowed values: 1 (Customer), 2 (Seller)");
    }
}

public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IHashService hasher,
    IEmailService emailService) : IRequestHandler<RegisterUserCommand, string?>
{
    public async Task<string?> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.AnyAsync(new GetByNameUserSpec(request.Name)))
            throw new Exception("Such name is already exists");

        if (await userRepository.AnyAsync(new GetByEmailUserSpec(request.Email)))
            throw new Exception("This email is already registered");

        var newuser = new Domain.Entities.User
        (
            request.Name,
            request.Email,
            hasher.HashPassword(request.Password),
            request.UserRole,
            false
        );

        await userRepository.AddAsync(newuser, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailService.SendConfirmationEmailAsync(request.Email, cancellationToken);

        return $"send code to the your email {newuser.Email} vertify your email";
    }
}