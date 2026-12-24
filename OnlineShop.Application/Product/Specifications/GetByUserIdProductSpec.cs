using Ardalis.Specification;

namespace OnlineShop.Application.Product.Specifications;

public class GetByUserIdProductSpec : Specification<Domain.Entities.Product>
{
    public GetByUserIdProductSpec(int userId)
    {
        Query.Where(x => x.UserId == userId && x.IsDeleted == false);
    }
}