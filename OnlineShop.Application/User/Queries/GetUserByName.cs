using FluentValidation;
using MediatR;
using OnlineShop.Application.User.Dtos;
using OnlineShop.Application.User.Specifications;

namespace OnlineShop.Application.User.Queries;

public record GetUserByName(string Name) : IRequest<UserDto?>;

// ReSharper disable once UnusedType.Global
public class GetUserByNameValidator : AbstractValidator<GetUserByName>
{
    public  GetUserByNameValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Name is required");
    }
}

public class GetUserByNameHandler(IUserRepository repository) : IRequestHandler<GetUserByName, UserDto?>
{
    public async Task<UserDto?> Handle(GetUserByName request, CancellationToken cancellationToken)
    {
        var user = await repository.FirstOrDefaultAsync(new GetByNameUserSpec(request.Name));
        
        if(user is null || user.IsDeleted)
            return null;
            
        return new UserDto(user.UserId, user.Name, user.Email, user.Role);
    }
}