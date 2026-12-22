using FluentValidation;
using MediatR;
using OnlineShop.Application.User;
using OnlineShop.Application.User.Specifications;
using OnlineShop.Application.UserAddress.Specifications;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.UserAddress.Commands;

public record UpdateUserAddressCommand(
    string Name,
    Jamoat? Jamoat,
    Region? Region,
    Microdistrict? Microdistrict,
    PlaceType? PlaceType,
    string? Street,
    string? BuildNumber,
    string? HouseNumber) : IRequest<string>;

// ReSharper disable once UnusedType.Global
public class UpdateUserAddressCommandValidator : AbstractValidator<UpdateUserAddressCommand>
{
    public UpdateUserAddressCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().NotNull().WithMessage("Name is required")
            .MaximumLength(30).WithMessage("Name cannot exceed 30 characters");

        RuleFor(x => x.Jamoat)
            .IsInEnum().WithMessage("Jamoat is invalid");

        RuleFor(x => x.Region)
            .IsInEnum().WithMessage("Region is invalid");

        RuleFor(x => x.Microdistrict)
            .IsInEnum().WithMessage("Microdistrict is invalid");

        RuleFor(x => x.PlaceType)
            .IsInEnum().WithMessage("Place Type is invalid");

        RuleFor(x => x.Street)
            .MaximumLength(100).WithMessage("Street cannot exceed 30 characters");

        RuleFor(x => x.BuildNumber)
            .MaximumLength(20).WithMessage("BuildNumber cannot exceed 20 characters");

        RuleFor(x => x.HouseNumber)
            .MaximumLength(20).WithMessage("House Number cannot exceed 20 characters");
    }
}

public class UpdateUserAddressCommandHandler(
    IUserRepository userRepository,
    IUserAddressRepository userAddressRepository) : IRequestHandler<UpdateUserAddressCommand, string>
{
    public async Task<string> Handle(UpdateUserAddressCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.Name));

        if (user is null)
            throw new Exception("User not found");

        var useraddress = await userAddressRepository.FirstOrDefaultAsync(new GetByUserIdUserAddressSpec(user.UserId));

        if (useraddress is null)
            throw new Exception("UserAddress not found");

        if (request.Jamoat.HasValue)
        {
            if (request.Microdistrict.HasValue)
                throw new Exception("You can't assigned Microdistrict and Jamoat");

            if (request.Region.HasValue)
                throw new Exception("You can't assigned Region and Jamoat");

            if (useraddress.Jamoat == request.Jamoat)
                throw new Exception("You can't assigned a current Jamoat");
            
            if(useraddress.Region.HasValue)
                useraddress.Region = null;
            
            if(useraddress.Microdistrict.HasValue)
                useraddress.Microdistrict = null;

            useraddress.Jamoat = request.Jamoat;
        }

        if (request.Microdistrict.HasValue)
        {
            if (request.Jamoat.HasValue)
                throw new Exception("You can't assigned Microdistrict and Jamoat");

            if (request.Region.HasValue)
                throw new Exception("You can't assinged Region and Microdistrict");

            if (useraddress.Microdistrict == request.Microdistrict)
                throw new Exception("You can't assigned a current Microdistrict");

            if(useraddress.Region.HasValue)
                useraddress.Region = null;
            
            if(useraddress.Jamoat.HasValue)
                useraddress.Jamoat = null;
            
            useraddress.Microdistrict = request.Microdistrict;
        }

        if (request.Region.HasValue)
        {
            if (request.Microdistrict.HasValue)
                throw new Exception("You can't assigned Microdistrict and Region");

            if (request.Jamoat.HasValue)
                throw new Exception("You can't assinged Region and Jamoat");

            if (useraddress.Region == request.Region)
                throw new Exception("You can't assinged a current Region");
            
            if(useraddress.Microdistrict.HasValue)
                useraddress.Microdistrict = null;
            
            if(useraddress.Jamoat.HasValue)
                useraddress.Jamoat = null;
            
            useraddress.Region = request.Region;
        }

        if (!string.IsNullOrWhiteSpace(request.Street))
        {
            if (!string.IsNullOrWhiteSpace(request.BuildNumber))
                throw new Exception("You can't assigned Street and BuildNumber");

            if (useraddress.Street == request.Street)
                throw new Exception("You can't assigned a current Street");

            if(useraddress.BuildNumber != null)
                useraddress.BuildNumber = null;
            
            useraddress.Street = request.Street;
        }

        if (!string.IsNullOrWhiteSpace(request.BuildNumber))
        {
            if (!string.IsNullOrWhiteSpace(request.Street))
                throw new Exception("You can't assigned Street and BuildNumber");

            if (useraddress.BuildNumber == request.BuildNumber)
                throw new Exception("You can't assigned a current BuildNumber");

            if(useraddress.Street != null)
                useraddress.Street = null;
            
            useraddress.BuildNumber = request.BuildNumber;
        }

        if (request.PlaceType.HasValue)
            useraddress.PlaceType = request.PlaceType.Value;

        if (!string.IsNullOrWhiteSpace(request.HouseNumber))
            useraddress.HouseNumber = request.HouseNumber;
        
        await userAddressRepository.UpdateAsync(useraddress);

        return $"{user.Name} UserAddress updated successfully";
    }
}