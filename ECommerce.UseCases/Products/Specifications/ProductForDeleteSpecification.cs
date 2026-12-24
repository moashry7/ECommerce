using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications
{
    public sealed class ProductForDeleteSpecification : Specification<Product>
    {
        public ProductForDeleteSpecification(Guid id)
        {
            Query.Where(p => p.Id == id).AsTracking();
        }
    }
}
