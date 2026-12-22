using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.Product.Specifications;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;

namespace OnlineShop.Application.Product.Commands;

public record DeleteProductCommand(int ProductId,string UserName,string Password) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotNull().NotEmpty().WithMessage("Product Id is required")
            .GreaterThan(0).WithMessage("Product id must be greater than 0");

        RuleFor(x => x.UserName)
            .NotNull().NotEmpty().WithMessage("Username is required");

        RuleFor(x => x.Password)
            .NotNull().NotEmpty().WithMessage("Password is required");
    }
}

public class DeleteProductCommandHandler(
    IUserRepository userRepository,
    IProductRepository productRepository,
    IHashService hashService,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteProductCommand, string>
{
    public async Task<String> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.UserName), cancellationToken);

        if (user is null)
            throw new Exception($"User {request.UserName} is not found");

        if(user.IsDeleted)
            throw new Exception($"User {request.UserName} is already deleted");
        
        if (!hashService.VerifyPassword(request.Password, user.Password))
            throw new Exception("Password is not matched");

        var product = await productRepository.FirstOrDefaultAsync(new GetByIdProductSpec(request.ProductId), cancellationToken);
        
        if(product is null)
            throw new Exception("Product not  found");

        await productRepository.DeleteAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return $"Product {request.ProductId} deleted successfully";
    }
}