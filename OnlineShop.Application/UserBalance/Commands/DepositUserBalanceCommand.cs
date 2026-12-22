using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Application.UserBalance.Specifications;

namespace OnlineShop.Application.UserBalance.Commands;

public record DepositUserBalanceCommand(string UserName,string Password,decimal Balance) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class DepositUserBalanceValidator : AbstractValidator<DepositUserBalanceCommand>
{
    public DepositUserBalanceValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().NotNull().WithMessage("UserName is required")
            .MaximumLength(30).WithMessage("UserName cannot exceed 30 characters");
        
        RuleFor(x => x.Balance)
            .NotEmpty().NotNull().WithMessage("Balance is required")
            .GreaterThan(0)
            .LessThan(999999)
            .WithMessage("Balance must be greater than 0");
        
        RuleFor(x => x.Password)
            .NotEmpty().NotNull().WithMessage("Password is required")
            .MaximumLength(256).WithMessage("Password cannot exceed 30 characters");
    }
}

public class DepositUserBalanceCommandHandler(
    IUserRepository userRepository,
    IUserBalanceRepository userBalanceRepository,
    IHashService hashService,
    IUnitOfWork unitOfWork) : IRequestHandler<DepositUserBalanceCommand, string>
{
    public async Task<string> Handle(DepositUserBalanceCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.UserName), cancellationToken);
        
        if(user is null)
            throw new Exception("User is not found");

        if (!hashService.VerifyPassword(request.Password, user.Password))
            throw new Exception("Password not matched");
        
        var userbalance = await userBalanceRepository.FirstOrDefaultAsync(
            new GetByUserNameUserBalanceSpec(request.UserName),cancellationToken);

        if(userbalance is null)
            throw new Exception("UserBalance is not found");
        
        userbalance.Deposit(request.Balance);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return "Balance topped up successfully";
    }
}