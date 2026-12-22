using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Helper.interfaces;
using OnlineShop.Application.Helper.Pagination;
using OnlineShop.Application.Product.Dtos;
using OnlineShop.Domain.Enum;

namespace OnlineShop.Application.Product.Queries;

public record GetAllProductsQuery(
    string? Search = null,
    ProductCategory? Category = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? IsByWeight = null,
    ProductSort Sort = ProductSort.Newest,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PagedResult<ProductDto>>;

// ReSharper disable once UnusedType.Global
public class GetAllProductsQueryValidator : AbstractValidator<GetAllProductsQuery>
{
    public GetAllProductsQueryValidator()
    {
        RuleFor(x => x.Search).MaximumLength(100);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Sort).IsInEnum();

        RuleFor(x => x.MinPrice).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MaxPrice).GreaterThanOrEqualTo(0m);
        RuleFor(x => x)
            .Must(x => x.MinPrice is null || x.MaxPrice is null || x.MinPrice <= x.MaxPrice)
            .WithMessage("MinPrice must not be greater than MaxPrice");

        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}

public class GetAllProductsQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetAllProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Products
            .AsNoTracking()
            .Where(p => !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();

            query = query.Where(p => p.Name.ToLower().Contains(term) || p.Description.ToLower().Contains(term));
        }

        if (request.Category.HasValue)
            query = query.Where(p => p.Category == request.Category.Value);

        if (request.MinPrice.HasValue)
            query = query.Where(p => p.Price >= request.MinPrice.Value);

        if (request.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= request.MaxPrice.Value);

        if (request.IsByWeight.HasValue)
            query = query.Where(p => p.IsByWeight == request.IsByWeight.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = request.Sort switch
        {
            ProductSort.PriceAsc => query.OrderBy(p => p.Price).ThenBy(p => p.ProductId),
            ProductSort.PriceDesc => query.OrderByDescending(p => p.Price).ThenBy(p => p.ProductId),
            ProductSort.NameAsc => query.OrderBy(p => p.Name).ThenBy(p => p.ProductId),
            _ => query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.ProductId)
        };

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductDto(
                p.ProductId,
                p.Name,
                p.Category,
                p.Description,
                p.Price,
                p.IsByWeight,
                p.Quantity,
                p.Weight,
                p.UserId,
                p.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}