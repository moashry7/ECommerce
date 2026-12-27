using ECommerce.Domain.Entities;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications
{
    public class ProductsListSpecification : Specification<Product, GetAllProductsResponse>
    {
        public ProductsListSpecification()
        {
            Query
                .OrderBy(product => product.Name)
                .Select(product => new GetAllProductsResponse(
                  product.Id,
                  product.Name,
                  product.Description,
                  product.Price,
                  product.PictureUrl,
                  ProductBrand: product.ProductBrand.Name,
                  ProductType: product.ProductType.Name
                ));
                
        }
    
    }
}
