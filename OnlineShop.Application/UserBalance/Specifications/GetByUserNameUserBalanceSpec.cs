using Ardalis.Specification;

namespace OnlineShop.Application.UserBalance.Specifications;

public class GetByUserNameUserBalanceSpec : Specification<Domain.Entities.UserBalance>
{
    public GetByUserNameUserBalanceSpec(string username)
    {
        Query.Where(x=> x.UserName == username)
            .Include(x=>x.User);
    }
}