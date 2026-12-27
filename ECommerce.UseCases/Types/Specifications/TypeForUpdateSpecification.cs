using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Types.Specifications
{
    public sealed class TypeForUpdateSpecification : Specification<ProductType>
    {
        public TypeForUpdateSpecification(Guid id)
        {
            Query.Where(t => t.Id == id).AsTracking();
        }
    
    }
}
