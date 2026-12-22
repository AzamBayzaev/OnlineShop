using Ardalis.Specification;

namespace OnlineShop.Application.HelperSpecifications;

public class GetByEmailVertificationSpec : Specification<Domain.Entities.Vertification>
{
    public GetByEmailVertificationSpec(string email)
    {
        Query.Where(u => u.Email == email);
    }
}