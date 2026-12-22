using FluentValidation;
using MediatR;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.UserAddress.Commands;

public record CreateUserAddressCommand(
    string UserName,
    Jamoat? Jamoat,
    Region? Region,
    Microdistrict? Microdistrict,
    PlaceType PlaceType,
    string? Street,
    string? BuildNumber,
    string HouseNumber) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class CreateUserAddressCommandValidator : AbstractValidator<CreateUserAddressCommand>
{
    public CreateUserAddressCommandValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().NotNull().WithMessage("Name is required")
            .MaximumLength(30).WithMessage("Name cannot exceed 30 characters");

        RuleFor(x => x.Jamoat)
            .IsInEnum().WithMessage("Jamoat is invalid");
        
        RuleFor(x => x.Region)
            .IsInEnum().WithMessage("Region is invalid");
        
        RuleFor(x => x.Microdistrict)
            .IsInEnum().WithMessage("Microdistrict is invalid");
        
        RuleFor(x => x.PlaceType)
            .NotEmpty().NotNull().WithMessage("Place Type is required")
            .IsInEnum().WithMessage("Place Type is invalid");

        RuleFor(x => x.Street)
            .MaximumLength(100).WithMessage("Street cannot exceed 30 characters");
        
        RuleFor(x => x.BuildNumber)
            .MaximumLength(20).WithMessage("BuildNumber cannot exceed 20 characters");
        
        RuleFor(x => x.HouseNumber)
            .NotEmpty().NotNull().WithMessage("House Number is required")
            .MaximumLength(20).WithMessage("House Number cannot exceed 20 characters");
    }
}

public class CreateUserAddressCommandHandler
    (IUserRepository userRepository, 
    IUserAddressRepository userAddressRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateUserAddressCommand, string>
{
    public async Task<string> Handle(CreateUserAddressCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.UserName));

        if (user is null)
            throw new Exception("User not found");

        var useraddress = new Domain.Entities.UserAddress
        (
            userId: user.UserId,
            null,
            null,
            null,
            request.PlaceType,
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
            
            useraddress.Jamoat = request.Jamoat;
        }
        
        if (request.Microdistrict.HasValue)
        {
            if (request.Jamoat.HasValue)
                throw new Exception("You can't assinged Microdistrict and Jamoat");

            if (request.Region.HasValue)
                throw new Exception("You can't assinged Region and Microdistrict");
            
            useraddress.Microdistrict = request.Microdistrict;
        }
        
        if (request.Region.HasValue)
        {
            if (request.Microdistrict.HasValue)
                throw new Exception("You can't assinged Microdistrict and Region");

            if (request.Jamoat.HasValue)
                throw new Exception("You can't assinged Region and Jamoat");
            
            useraddress.Region = request.Region;
        }
        
        if(request.Jamoat is null && request.Region is null && request.Microdistrict is null)
            throw new Exception("You should assinged Region or Jamoat or Microdistrict");
        
        if (!string.IsNullOrWhiteSpace(request.Street))
        {
            if (!string.IsNullOrWhiteSpace(request.BuildNumber))
                throw new Exception("You can't assinged Street and BuildNumber");
            
            useraddress.Street = request.Street;
        }
        
        if (!string.IsNullOrWhiteSpace(request.BuildNumber))
        {
            if (!string.IsNullOrWhiteSpace(request.Street))
                throw new Exception("You can't assinged Street and BuildNumber");
            
            useraddress.BuildNumber = request.BuildNumber;
        }

        if(request.BuildNumber is null && request.Street is null)
            throw new Exception("You should assinged Street or BuildNumber");
        
        await userAddressRepository.AddAsync(useraddress);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return $"{user.Name}'s  UserAddress created successfully";
    }
}