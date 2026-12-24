using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications
{
    public sealed class BrandForDeleteSpecification : Specification<ProductBrand>
    {
        public BrandForDeleteSpecification(Guid id)
        {
            Query.Where(b => b.Id == id).AsTracking();
        }
    }
}
