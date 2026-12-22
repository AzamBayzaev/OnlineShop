using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.Product;
using OnlineShop.Application.Product.Specifications;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.ProductAddress.Commands;

public record CreateProductAddressCommand(
    int ProductId,
    Jamoat? Jamoat,
    Region? Region,
    Microdistrict? Microdistrict,
    ProductmanufacturePlace ProductmanufacturePlace,
    string? Street,
    string? BuildNumber,
    string HouseNumber) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class CreateProductAddressCommandValidator : AbstractValidator<CreateProductAddressCommand>
{
    public CreateProductAddressCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product Id must be greater than 0");

        RuleFor(x => x.Jamoat)
            .IsInEnum().WithMessage("Jamoat is invalid");

        RuleFor(x => x.Region)
            .IsInEnum().WithMessage("Region is invalid");

        RuleFor(x => x.Microdistrict)
            .IsInEnum().WithMessage("Microdistrict is invalid");

        RuleFor(x => x.ProductmanufacturePlace)
            .NotEmpty().NotNull().WithMessage("ProductmanufacturePlace is required")
            .IsInEnum().WithMessage("ProductmanufacturePlace is invalid");

        RuleFor(x => x.Street)
            .MaximumLength(100).WithMessage("Street cannot exceed 30 characters");

        RuleFor(x => x.BuildNumber)
            .MaximumLength(20).WithMessage("BuildNumber cannot exceed 20 characters");

        RuleFor(x => x.HouseNumber)
            .NotEmpty().NotNull().WithMessage("House Number is required")
            .MaximumLength(20).WithMessage("House Number cannot exceed 20 characters");
    }
}

public class CreateProductAddressCommandHandler(
    IProductRepository productRepository,
    IProductAddressRepository productAddressRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateProductAddressCommand, string>
{
    public async Task<string> Handle(CreateProductAddressCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.FirstOrDefaultAsync(new GetByIdProductSpec(request.ProductId), cancellationToken);

        if (product is null)
            throw new Exception("Product not found");
        
        var productaddress = new Domain.Entities.ProductAddress
        (
            product.ProductId,
            null,
            null,
            null,
            request.ProductmanufacturePlace,
            null,
            null,
            request.HouseNumber
        );   
        
        if (request.Jamoat.HasValue)
        {
            if (request.Microdistrict.HasValue)
                throw new Exception("You can't assinged Microdistrict and Jamoat");

            if (request.Region.HasValue)
                throw new Exception("You can't assinged Region and Jamoat");
            
            productaddress.Jamoat = request.Jamoat;
        }
        
        if (request.Microdistrict.HasValue)
        {
            if (request.Jamoat.HasValue)
                throw new Exception("You can't assinged Microdistrict and Jamoat");

            if (request.Region.HasValue)
                throw new Exception("You can't assinged Region and Microdistrict");
            
            productaddress.Microdistrict = request.Microdistrict;
        }
        
        if (request.Region.HasValue)
        {
            if (request.Microdistrict.HasValue)
                throw new Exception("You can't assinged Microdistrict and Region");

            if (request.Jamoat.HasValue)
                throw new Exception("You can't assinged Region and Jamoat");
            
            productaddress.Region = request.Region;
        }
        if(request.Jamoat is null && request.Region is null && request.Microdistrict is null)
            throw new Exception("You should assinged Region or Jamoat or Microdistrict");
        
        if (!string.IsNullOrWhiteSpace(request.Street))
        {
            if (!string.IsNullOrWhiteSpace(request.BuildNumber))
                throw new Exception("You can't assinged Street and BuildNumber");
            
            productaddress.Street = request.Street;
        }
        
        if (!string.IsNullOrWhiteSpace(request.BuildNumber))
        {
            if (!string.IsNullOrWhiteSpace(request.Street))
                throw new Exception("You can't assinged Street and BuildNumber");
            
            productaddress.BuildNumber = request.BuildNumber;
        }

        if(request.BuildNumber is null && request.Street is null)
            throw new Exception("You should assinged Street or BuildNumber");
        
        await productAddressRepository.AddAsync(productaddress);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return $"{product.Name}'s ProductAddress created successfully";
    }
}