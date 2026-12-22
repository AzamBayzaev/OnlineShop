using Ardalis.Specification;

namespace OnlineShop.Application.User.Specifications;

public class GetByIdUserSpec : Specification<Domain.Entities.User>
{
    public GetByIdUserSpec(int id)
    {
        Query.Where(user => user.UserId == id && user.IsDeleted == false);
    }
}