using Ardalis.Specification;

namespace OnlineShop.Application.Product.Specifications;

public class GetByNameProductSpec : Specification<Domain.Entities.Product>
{
    public GetByNameProductSpec(string productName)
    {
        Query.Where(p => p.Name == productName && p.IsDeleted == false);
    }
}