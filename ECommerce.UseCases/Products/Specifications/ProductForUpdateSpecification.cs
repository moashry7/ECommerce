using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications
{
    public sealed class ProductForUpdateSpecification : Specification<Product>
    {
        public ProductForUpdateSpecification(Guid id)
        {
            Query.Where(p => p.Id == id).AsTracking(); 
        }
    }
}
