
using ECommerce.Domain.Entities;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications
{
    public class ProductByIdSpecification : Specification<Product, GetProductByIdResponse>
    {
        public ProductByIdSpecification(Guid id)
        {
            Query
                .Where(product => product.Id == id)
                .Select(product => new GetProductByIdResponse(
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

