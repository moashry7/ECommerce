using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Identity.Specifications;

public sealed class DefaultAddressesSpecification : Specification<UserAddress>
{
    public DefaultAddressesSpecification(Guid userId)
    {
        Query.Where(a => a.UserId == userId && (a.IsDefaultShipping || a.IsDefaultBilling))
             .AsTracking();
    }
}
