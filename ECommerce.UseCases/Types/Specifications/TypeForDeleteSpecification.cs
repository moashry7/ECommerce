using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Types.Specifications
{
    public sealed class TypeForDeleteSpecification : Specification<ProductType>
    {
        public TypeForDeleteSpecification(Guid id)
        {
            Query.Where(t => t.Id == id).AsTracking();
        }   
    }
}
