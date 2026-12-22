using FluentValidation;
using MediatR;
using OnlineShop.Application.Product;
using OnlineShop.Application.Product.Specifications;
using OnlineShop.Application.ProductAddress.Specifications;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.ProductAddress.Commands;

public record UpdateProductAddressCommand(
    int ProductId,
    Jamoat? Jamoat,
    Region? Region,
    Microdistrict? Microdistrict,
    ProductmanufacturePlace? ProductmanufacturePlace,
    string? Street,
    string? BuildNumber,
    string? HouseNumber) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class UpdateProductAddressCommandValidator : AbstractValidator<UpdateProductAddressCommand>
{
    public UpdateProductAddressCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product id must be greater than 0");

        RuleFor(x => x.Jamoat)
            .IsInEnum().WithMessage("Jamoat is invalid");

        RuleFor(x => x.Region)
            .IsInEnum().WithMessage("Region is invalid");

        RuleFor(x => x.Microdistrict)
            .IsInEnum().WithMessage("Microdistrict is invalid");

        RuleFor(x => x.ProductmanufacturePlace)
            .IsInEnum().WithMessage("Place Type is invalid");

        RuleFor(x => x.Street)
            .MaximumLength(100).WithMessage("Street cannot exceed 30 characters");

        RuleFor(x => x.BuildNumber)
            .MaximumLength(20).WithMessage("BuildNumber cannot exceed 20 characters");

        RuleFor(x => x.HouseNumber)
            .MaximumLength(20).WithMessage("House Number cannot exceed 20 characters");
    }
}

public class UpdateProductAddressCommandHandler(
    IProductAddressRepository productAddressRepository,
    IProductRepository productRepository) : IRequestHandler<UpdateProductAddressCommand, string>
{
    public async Task<string> Handle(UpdateProductAddressCommand request, CancellationToken cancellationToken)
    {
        var product =
            await productRepository.FirstOrDefaultAsync(new GetByIdProductSpec(request.ProductId), cancellationToken);

        if (product is null)
            throw new Exception("Product not found");

        var productAddress =
            await productAddressRepository.FirstOrDefaultAsync(new GetByProductIdProductAddressSpec(request.ProductId));
        
        if(productAddress is null)
            throw new Exception("ProductAddress not found");
        
        if (request.Jamoat.HasValue)
        {
            if (request.Microdistrict.HasValue)
                throw new Exception("You can't assigned Microdistrict and Jamoat");

            if (request.Region.HasValue)
                throw new Exception("You can't assigned Region and Jamoat");

            if (productAddress.Jamoat == request.Jamoat)
                throw new Exception("You can't assigned a current Jamoat");
            
            if(productAddress.Region.HasValue)
                productAddress.Region = null;
            
            if(productAddress.Microdistrict.HasValue)
                productAddress.Microdistrict = null;

            productAddress.Jamoat = request.Jamoat;
        }

        if (request.Microdistrict.HasValue)
        {
            if (request.Jamoat.HasValue)
                throw new Exception("You can't assigned Microdistrict and Jamoat");

            if (request.Region.HasValue)
                throw new Exception("You can't assinged Region and Microdistrict");

            if (productAddress.Microdistrict == request.Microdistrict)
                throw new Exception("You can't assigned a current Microdistrict");

            if(productAddress.Region.HasValue)
                productAddress.Region = null;
            
            if(productAddress.Jamoat.HasValue)
                productAddress.Jamoat = null;
            
            productAddress.Microdistrict = request.Microdistrict;
        }

        if (request.Region.HasValue)
        {
            if (request.Microdistrict.HasValue)
                throw new Exception("You can't assigned Microdistrict and Region");

            if (request.Jamoat.HasValue)
                throw new Exception("You can't assinged Region and Jamoat");

            if (productAddress.Region == request.Region)
                throw new Exception("You can't assinged a current Region");
            
            if(productAddress.Microdistrict.HasValue)
                productAddress.Microdistrict = null;
            
            if(productAddress.Jamoat.HasValue)
                productAddress.Jamoat = null;
            
            productAddress.Region = request.Region;
        }
        
        if (!string.IsNullOrWhiteSpace(request.Street))
        {
            if (!string.IsNullOrWhiteSpace(request.BuildNumber))
                throw new Exception("You can't assigned Street and BuildNumber");

            if (productAddress.Street == request.Street)
                throw new Exception("You can't assigned a current Street");

            if(productAddress.BuildNumber != null)
                productAddress.BuildNumber = null;
            
            productAddress.Street = request.Street;
        }

        if (!string.IsNullOrWhiteSpace(request.BuildNumber))
        {
            if (!string.IsNullOrWhiteSpace(request.Street))
                throw new Exception("You can't assigned Street and BuildNumber");

            if (productAddress.BuildNumber == request.BuildNumber)
                throw new Exception("You can't assigned a current BuildNumber");

            if(productAddress.Street != null)
                productAddress.Street = null;
            
            productAddress.BuildNumber = request.BuildNumber;
        }
        
        if (!string.IsNullOrWhiteSpace(request.HouseNumber))
            productAddress.HouseNumber = request.HouseNumber;

        if (request.ProductmanufacturePlace.HasValue)
            productAddress.ProductmanufacturePlace = request.ProductmanufacturePlace.Value;

        await productAddressRepository.UpdateAsync(productAddress);

        return $"{product.Name} ProductAddress updated successfully";
    }
}