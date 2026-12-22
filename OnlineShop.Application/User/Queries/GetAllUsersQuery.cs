using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.User.Dtos;
using OnlineShop.Application.Helper.interfaces;

namespace OnlineShop.Application.User.Queries;

public record GetAllUsersQuery(int PageNumber,int PageSize = 20) : IRequest<List<UserDto>>;

public class GetAllUsersQueryHandler(IAppDbContext db) : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var result = await db.Users
            .AsNoTracking()
            .Where(x=>x.IsDeleted==false)
            .OrderBy(x => x.UserId)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x=> new UserDto(x.UserId,x.Name,x.Email,x.Role))
            .ToListAsync();
        
        return result;
    }
}