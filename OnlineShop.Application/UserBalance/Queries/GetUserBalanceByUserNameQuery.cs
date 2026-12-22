using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Application.UserBalance.Dtos;
using OnlineShop.Application.UserBalance.Specifications;

namespace OnlineShop.Application.UserBalance.Queries;

public record GetUserBalanceByUserNameQuery(string UserName, string Password) : IRequest<UserBalanceDto>;

// ReSharper disable once UnusedType.Global
public class GetUserBalanceByUserNameValidator : AbstractValidator<GetUserBalanceByUserNameQuery>
{
    public GetUserBalanceByUserNameValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().NotNull().WithMessage("UserName is required");

        RuleFor(x => x.Password)
            .NotEmpty().NotNull().WithMessage("Password is required");
    }
}

public class GetUserBalanceByUserNameQueryHandler(
    IUserBalanceRepository userBalanceRepository,
    IHashService hashService,
    IUserRepository userRepository) : IRequestHandler<GetUserBalanceByUserNameQuery, UserBalanceDto>
{
    public async Task<UserBalanceDto> Handle(GetUserBalanceByUserNameQuery request, CancellationToken cancellationToken)
    {
        var userbalance = await userBalanceRepository.FirstOrDefaultAsync(
            new GetByUserNameUserBalanceSpec(request.UserName), cancellationToken);

        if (userbalance is null)
            throw new Exception("UserBalance not found");

        var user = await userRepository.FirstOrDefaultAsync(
            new GetByNameUserSpec(request.UserName), cancellationToken);

        if (user is null)
            throw new Exception("User not found");

        if (!hashService.VerifyPassword(request.Password, user.Password))
            throw new Exception("Password not matched");

        return new UserBalanceDto(userbalance.UserId, userbalance.UserName, userbalance.Balance);
    }
}