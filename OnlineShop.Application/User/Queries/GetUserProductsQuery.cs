using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.User.Specifications;

namespace OnlineShop.Application.User.Queries;

public record GetUserProductsQuery(string Name) : IRequest<List<Domain.Entities.Product>>;

// ReSharper disable once UnusedType.Global
public class GetUserProductsValidator : AbstractValidator<GetUserProductsQuery>
{
    public  GetUserProductsValidator()
    {
        RuleFor(x => x.Name)
            .NotNull().NotEmpty().WithMessage("Name is required");
    }
}

public class GetUserProductsQueryHandler(
    IUserRepository userRepository,
    IAppDbContext appDbContext) : IRequestHandler<GetUserProductsQuery, List<Domain.Entities.Product>>
{
    public async Task<List<Domain.Entities.Product>> Handle(GetUserProductsQuery request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.FirstOrDefaultAsync(new GetByNameUserSpec(request.Name), cancellationToken);

        if (user is null)
            throw new Exception("User not found");
        
        var products = appDbContext.Products
            .AsNoTracking()
            .Where(x=>x.UserId == user.UserId && !x.IsDeleted)
            .OrderBy(x=>x.Name)
            .ToListAsync();

        return await products;
    }
}