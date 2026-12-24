using Ardalis.Specification;

namespace OnlineShop.Application.Product.Specifications;

public class GetByIdProductSpec : Specification<Domain.Entities.Product>
{
    public GetByIdProductSpec(int productId)
    {
        Query.Where(p => p.ProductId == productId && p.IsDeleted == false);
    }
}