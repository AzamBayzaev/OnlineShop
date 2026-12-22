using FluentValidation;
using MediatR;
using OnlineShop.Application.User.Dtos;

namespace OnlineShop.Application.User.Queries;

public record GetByIdUserQuery(int Userid) : IRequest<UserDto?>;

// ReSharper disable once UnusedType.Global
public class GetByIdUserValidator : AbstractValidator<GetByIdUserQuery>
{
    public GetByIdUserValidator()
    {
        RuleFor(x => x.Userid).NotEmpty().GreaterThan(0).WithMessage("Please select a User");
    }
}

public class GetByIdUserQueryHandler(IUserRepository repository) : IRequestHandler<GetByIdUserQuery, UserDto?>
{
    public async Task<UserDto?> Handle(GetByIdUserQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(request.Userid);
        
        if(user is null || user.IsDeleted)
            return null;
        
        return new UserDto(user.UserId, user.Name, user.Email, user.Role);
    }
}