using FluentValidation;
using MediatR;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.UserBalance;
using OnlineShop.Application.UserBalance.Specifications;

namespace OnlineShop.Application.User.Commands;

public record ChangeUserNameCommand(string CurrentName,string NewName, string Password) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class ChangeUserNameValidator : AbstractValidator<ChangeUserNameCommand>
{
    public ChangeUserNameValidator()
    {
        RuleFor(u => u.NewName)
            .NotEmpty().NotNull().MaximumLength(30).WithMessage("Name cannot exceed 30 characters");

        RuleFor(u => u.CurrentName)
            .NotEmpty().NotNull().WithMessage("Name cannot exceed 30 characters");

        RuleFor(u => u.Password)
            .NotEmpty().NotNull().WithMessage("Password is required")
            .MaximumLength(255).WithMessage("Password cannot exceed 30 characters");
    }
}

public class ChangeUserNameCommandHandler(
    IUserRepository userRepository,
    IHashService hashService,
    IUserBalanceRepository userBalanceRepository) : IRequestHandler<ChangeUserNameCommand, string>
{
    public async Task<string> Handle(ChangeUserNameCommand request, CancellationToken cancellationToken)
    {
        if(await userRepository.AnyAsync(new GetByNameUserSpec(request.NewName), cancellationToken))
            throw new Exception($"User with this name {request.NewName} already exists");
        
        var currentuser = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.CurrentName), cancellationToken);

        if(currentuser is null)
            throw new Exception("Current user not found");
        
        if (!hashService.VerifyPassword(request.Password, currentuser.Password))
            throw new Exception("Password is not matched");

        var userbalance =
            await userBalanceRepository.FirstOrDefaultAsync(new GetByUserNameUserBalanceSpec(request.CurrentName),
                cancellationToken);

        if (userbalance == null)
            throw new Exception("UserName in User_Balance does not equal with UserName in User");

        userbalance.UserName = request.NewName;
        currentuser.Name = request.NewName;
        
        await userRepository.UpdateAsync(currentuser);
        await userBalanceRepository.UpdateAsync(userbalance);
        
        return $"Successfully changed Name into {currentuser.Name}";
    }
}