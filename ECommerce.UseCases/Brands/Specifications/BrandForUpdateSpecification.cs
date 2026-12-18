using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications
{
    public sealed class BrandForUpdateSpecification : Specification<ProductBrand>
    {
        public BrandForUpdateSpecification(Guid id)
        {
            Query.Where(b => b.Id == id);
        }
    }
}
