using Ardalis.Specification;

namespace OnlineShop.Application.Helper.Specifications;

public class GetByHashTokenSpec : Specification<Domain.Entities.Token>
{
    public GetByHashTokenSpec(string hashToken)
    {
        Query.Where(x => x.HashToken == hashToken);
    }
}