using ECommerce.Domain.Entities;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications;

public sealed class ProductsByBrandSpecification : Specification<Product>
{
    public ProductsByBrandSpecification(Guid id) => Query.Where(p => p.ProductBrandId == id);
}

public sealed class ProductsByTypeSpecification : Specification<Product>
{
    public ProductsByTypeSpecification(Guid id) => Query.Where(p => p.ProductTypeId == id);
}

public sealed class BrandByNameSpecification : Specification<ProductBrand>
{
    public BrandByNameSpecification(string name) => Query.Where(b => b.Name == name);
}

public sealed class TypeByNameSpecification : Specification<ProductType>
{
    public TypeByNameSpecification(string name) => Query.Where(t => t.Name == name);
}