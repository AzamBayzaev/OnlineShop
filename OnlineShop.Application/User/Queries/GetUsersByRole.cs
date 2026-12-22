using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.User.Dtos;
using OnlineShop.Domain.Enum;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Application.User.Queries;

public record GetUsersByRole(UserRole Role,int PageNumber,int PageSize = 20) : IRequest<List<UserDto>>;

// ReSharper disable once UnusedType.Global
public class GetUsersByRoleValidator : AbstractValidator<GetUsersByRole>
{
    public GetUsersByRoleValidator()
    {
        RuleFor(r => r.Role).IsInEnum().NotNull().NotEmpty().WithMessage("Role is required");
    }
}

public class GetUsersByRoleHandler(IAppDbContext db) : IRequestHandler<GetUsersByRole, List<UserDto>>
{
    public async Task<List<UserDto>> Handle(GetUsersByRole request, CancellationToken cancellationToken)
    {
        List<UserDto> result = await db.Users
            .AsNoTracking()
            .Where(x => x.Role == request.Role && x.IsDeleted == false)
            .OrderBy(x => x.UserId)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new UserDto(x.UserId, x.Name, x.Email, x.Role))
            .ToListAsync();
        
        return result;
    }
}