using Ardalis.Specification;

namespace OnlineShop.Application.ProductAddress.Specifications;

public class GetByProductIdProductAddressSpec : Specification<Domain.Entities.ProductAddress>
{
    public GetByProductIdProductAddressSpec(int productId)
    {
        Query.Where(p => p.ProductId == productId);
    }
}