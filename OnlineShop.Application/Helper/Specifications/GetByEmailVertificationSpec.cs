using Ardalis.Specification;

namespace OnlineShop.Application.Helper.Specifications;

public class GetByEmailVertificationSpec : Specification<Domain.Entities.Vertification>
{
    public GetByEmailVertificationSpec(string email)
    {
        Query.Where(u => u.Email == email);
    }
}