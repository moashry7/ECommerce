using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications;

public sealed class ProductsForBasketSpecification : Specification<Product, ProductForBasketResponse>
{
    public ProductsForBasketSpecification(List<Guid> ids)
    {
        Query
            .Where(product => ids.Contains(product.Id))
            .Select(product => new ProductForBasketResponse(
                product.Id,
                product.Name,
                product.PictureUrl,
                product.Price));
    }
}