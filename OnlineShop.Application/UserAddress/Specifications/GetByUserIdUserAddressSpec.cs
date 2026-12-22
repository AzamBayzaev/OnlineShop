using Ardalis.Specification;

namespace OnlineShop.Application.UserAddress.Specifications;

public class GetByUserIdUserAddressSpec : Specification<Domain.Entities.UserAddress>
{
    public GetByUserIdUserAddressSpec(int userid)
    {
        Query.Where(a => a.UserId == userid);
    }
}