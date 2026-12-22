using Ardalis.Specification;

namespace OnlineShop.Application.User.Specifications;

public class GetByEmailUserSpec : Specification<OnlineShop.Domain.Entities.User>
{
    public GetByEmailUserSpec(string email)
    {
        Query.Where(u => u.Email == email && u.IsDeleted == false);
    }
}