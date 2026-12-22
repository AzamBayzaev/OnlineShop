using FluentValidation;
using MediatR;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Application.User.Commands;

public record SoftDeleteUserCommand(string Name, string Password) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class SoftDeleteUserValidator : AbstractValidator<SoftDeleteUserCommand>
{
    public  SoftDeleteUserValidator()
    {
        RuleFor(u => u.Name).NotEmpty().WithMessage("Name is required");
        RuleFor(u => u.Password).NotEmpty().WithMessage("Password is required");
    }
}

public class SoftDeleteUserCommandHandler(
    IHashService hashService,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<SoftDeleteUserCommand, string>
{

    public async Task<string> Handle(SoftDeleteUserCommand request, CancellationToken cancellationToken)
    {
        var current = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.Name));
        
        if(current is null)
            throw new Exception(nameof(current));

        var result = hashService.VerifyPassword(request.Password, current.Password);
        
        if(result is false)
            throw new Exception("password is not correct");
        
        await userRepository.DeleteAsync(current);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return $"User {request.Name} is successfully deleted";
    }
}