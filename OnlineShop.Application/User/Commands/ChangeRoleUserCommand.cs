using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.User.Commands;

public record ChangeRoleUserCommand(string Name,string Password ,UserRole Role) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class ChangeRoleUserCommandValidator : AbstractValidator<ChangeRoleUserCommand>
{
    public ChangeRoleUserCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().NotNull().WithMessage("Email is required");
        
        RuleFor(c => c.Role)
            .IsInEnum().NotEmpty().NotNull().WithMessage("Role is required");
        
        RuleFor(c=>c.Password)
            .NotEmpty().NotNull().WithMessage("Password is required");
    }
}

public class ChangeRoleUserCommandHandler(
    IUserRepository userRepository,
    IHashService hashService) : IRequestHandler<ChangeRoleUserCommand, string>
{
    public async Task<string> Handle(ChangeRoleUserCommand request, CancellationToken cancellationToken)
    {
        var currnet = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.Name),cancellationToken);
        
        if(currnet == null)
            throw new Exception("User not found");

        if(!currnet.IsEmailVertify)
            throw new Exception("User email is not vertify");
        
        if (!hashService.VerifyPassword(request.Password, currnet.Password))
            throw new Exception("Incorent Password");

        if (currnet.Role == request.Role)
            throw new Exception("Yaou assign a current role");

        currnet.Role = request.Role;
        await userRepository.UpdateAsync(currnet);
        
        return $"Successfully changed {currnet.Name}";
    }
}