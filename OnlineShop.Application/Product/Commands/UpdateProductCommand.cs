using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.Product.Specifications;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.Product.Commands;

public record UpdateProductCommand(
    int ProductId,
    string? ProductName,
    ProductCategory? Category,
    string? Description,
    decimal? Price,
    bool? IsByWeight,
    int? Quantity,
    decimal? Weight,
    string UserName,
    string Password) :  IRequest<string>;

// ReSharper disable once UnusedType.Global
public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(c => c.ProductId)
            .NotEmpty().NotNull().WithMessage("Product Id is required");
        
        RuleFor(c => c.ProductName)
            .MaximumLength(30).WithMessage("Name cannot exceed 30 characters");

        RuleFor(c => c.Category)
            .IsInEnum();

        RuleFor(c => c.Description)
            .MaximumLength(200).WithMessage("Description cannot exceed 200 characters");

        RuleFor(c => c.UserName)
            .NotEmpty().NotNull().WithMessage("UserName is required");

        RuleFor(c => c.Password)
            .NotEmpty().NotNull().WithMessage("Password is required");
    }
}

public class UpdateProductCommandHandler(
    IProductRepository productRepository,
    IUserRepository userRepository,
    IHashService hashService,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateProductCommand, string>
{
    public async Task<string> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.UserName), cancellationToken);

        if (user is null)
            throw new Exception($"User {request.UserName} is not found");

        if (!hashService.VerifyPassword(request.Password, user.Password))
            throw new Exception("Password is not matched");

        var product = await productRepository.FirstOrDefaultAsync(new GetByIdProductSpec(request.ProductId), cancellationToken);
        
        if(product is null)
            throw new Exception("Product not found");

        if (product.UserId != user.UserId)
            throw new Exception($"User {user.Name} is not owner of product {product.Name}");
        
        if(product.IsDeleted)
            throw new Exception("Product is deleted");

        if (request.IsByWeight == true)
        {
            if(request.Quantity.HasValue)
                throw new Exception("Quantity can't be assigned");
            
            if(request.Weight is null)
                throw new Exception("Weight can't be null");
            
            if (request.Weight.HasValue)
            {
                if(product.Weight == request.Weight)
                    throw new  Exception($"Weight {request.Weight} is current Weight");
                
                product.Weight = request.Weight;
            }

            
            if (product.IsByWeight != request.IsByWeight)
                product.IsByWeight = true;

            if (product.Quantity.HasValue)
                product.Quantity = null;
            
            if (product.Weight == 0)
                product.IsDeleted = true;
        }

        if (request.IsByWeight == false)
        { 
            if(request.Weight.HasValue)
                throw new Exception("Weight can't be assigned");
           
            if(request.Quantity is null)
               throw new Exception("Quantity can't be null");
           
            if(product.Quantity == request.Quantity)
               throw new Exception($"{request.Quantity} is current Quantity");
           
            product.Quantity = request.Quantity;
           
            if(product.IsByWeight != request.IsByWeight)
                product.IsByWeight = false;

            if (product.Weight.HasValue)
                product.Weight = null;
            
            if(product.Quantity == 0)
                product.IsDeleted = true;
        }

        if (!string.IsNullOrWhiteSpace(request.ProductName))
        {
            if(product.Name == request.ProductName)
                throw new Exception($"Product {request.ProductName} is current productname");
            
            product.Name = request.ProductName;
        }

        if (request.Category.HasValue && product.Category != request.Category)
        {
            product.Category = request.Category.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Description))
        {
            if(product.Description == request.Description)
                throw new Exception("Description is current");
            
            product.Description = request.Description;
        }
        
        if (request.Price > 0)
        {
            if(product.Price == request.Price)
                throw new Exception($"Price {request.Price} is current productprice");
            
            product.Price = request.Price.Value;
        }
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return $"Product {product.Name} successfully updated";
    }
}