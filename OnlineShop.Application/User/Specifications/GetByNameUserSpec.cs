using Ardalis.Specification;

namespace OnlineShop.Application.User.Specifications;

public class GetByNameUserSpec : Specification<OnlineShop.Domain.Entities.User>
{
    public GetByNameUserSpec(string name)
    {
        Query.Where(u => u.Name == name && u.IsDeleted == false);
    }
}