using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.Product.Commands;

public record CreateProductCommand(
    string ProductName,
    ProductCategory Category,
    string Description,
    decimal Price,
    bool IsByWeight,
    int? Quantity,
    decimal? Weight,
    string UserName,
    string Password) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(c => c.ProductName)
            .NotEmpty().NotNull().WithMessage("Name is required")
            .MaximumLength(30).WithMessage("Name cannot exceed 30 characters");

        RuleFor(c => c.Category)
            .IsInEnum().NotEmpty().NotNull().WithMessage("Category is required");

        RuleFor(c => c.Description)
            .NotEmpty().NotNull().WithMessage("Description is required")
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");

        RuleFor(c => c.Price)
            .NotEmpty().NotNull().WithMessage("Price is required")
            .GreaterThan(0).WithMessage("Price must be greater than 0");

        RuleFor(c => c.IsByWeight)
            .NotNull().WithMessage("IsByWeight is required");

        RuleFor(c => c.UserName)
            .NotEmpty().NotNull().WithMessage("UserName is required");

        RuleFor(c => c.Password)
            .NotEmpty().NotNull().WithMessage("Password is required");
    }
}

public class CreateProductCommandHandler(
    IProductRepository productRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IHashService hashService) : IRequestHandler<CreateProductCommand, string>
{
    public async Task<string> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.UserName), cancellationToken);

        if (user == null)
            throw new Exception($"User {request.UserName} not found");

        if(!hashService.VerifyPassword(request.Password, user.Password))
            throw new Exception("Passwords do not match");
        
        var newproduct = new Domain.Entities.Product
        (request.ProductName,
            request.Category,
            request.Description,
            request.Price,
            request.IsByWeight,
            null,
            0,
            user.UserId);
        
        if (request.IsByWeight)
        {
            if ( request.Weight <= 0)
                throw new Exception("Weight must be greater than 0");

            if(request.Quantity.HasValue)
                throw new Exception("You can't assigned  Quantity");
            
            newproduct.Weight = request.Weight;
        }
        else
        {
            if (request.Quantity <= 0)
                throw new Exception("Quantity must be greater than 0");
            
            if (request.Weight.HasValue)
                throw new Exception("You can't assigned Weight");
            
            newproduct.Quantity = request.Quantity;
        }
        
        await productRepository.AddAsync(newproduct, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return $"Product {newproduct.Name} Id: {newproduct.ProductId} successfully created";
    }
}