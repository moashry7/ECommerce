using ECommerce.Domain.Entities;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Products.Enums;
using ECommerce.UseCases.Specifications;

namespace ECommerce.UseCases.Products.Specifications
{
    public sealed class ProductPagedSpecification : Specification<Product, GetAllProductsResponse>
    {
        public ProductPagedSpecification(string? search = null
            , Guid? brandId = null, Guid? typeId = null
            , ProductSortField? sortBy = null, bool sortDescending = false, int? pageNumber = null, int? pageSize = null)
        {
            var query = Query;
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(Product => Product.Name.Contains(term) || Product.Description.Contains(term));
            }

            if (brandId.HasValue)
                query = query.Where(Product => Product.ProductBrandId == brandId.Value);

            if (typeId.HasValue)
                query = query.Where(Product => Product.ProductTypeId == typeId.Value);

            if (sortBy is ProductSortField sortField)
                ApplySort(query, sortBy, sortDescending);

            query.Select(p => new GetAllProductsResponse(
                         p.Id,
                         p.Name,
                         p.Description,
                         p.Price,
                         p.PictureUrl,
                         p.ProductBrand.Name,
                         p.ProductType.Name
                     ));

            if (pageNumber.HasValue && pageSize.HasValue)
            {
                var skip = (pageNumber - 1) * pageSize.Value;

                query
                    .Skip(skip.Value)
                    .Take(pageSize.Value);

            }
        }

        private void ApplySort(ISpecificationBuilder<Product, GetAllProductsResponse> query, ProductSortField? sortBy, bool sortDescending)
        {
            switch (sortBy)
            {
                case ProductSortField.Name:
                    query = sortDescending ? query
                                                  .OrderByDescending(Product => Product.Name)
                                                  .ThenBy(Product => Product.Price)
                                                  .ThenBy(p => p.Id)
                                           : query
                                                  .OrderBy(Product => Product.Name)
                                                  .ThenBy(Product => Product.Price)
                                                  .ThenBy(p => p.Id);
                    break;

                case ProductSortField.Price:
                    query = sortDescending ? query
                                                  .OrderByDescending(Product => Product.Price)
                                                  .ThenBy(Product => Product.Name)
                                                  .ThenBy(p => p.Id)
                                           : query
                                                  .OrderBy(Product => Product.Price)
                                                  .ThenBy(Product => Product.Name)
                                                  .ThenBy(p => p.Id);
                    break;

                case ProductSortField.Brand:
                    query = sortDescending ? query
                                                  .OrderByDescending(Product => Product.ProductBrand.Name)
                                                  .ThenBy(Product => Product.Name)
                                                  .ThenBy(p => p.Id)
                                           : query
                                                  .OrderBy(Product => Product.ProductBrand.Name)
                                                  .ThenBy(Product => Product.Name)
                                                  .ThenBy(p => p.Id);
                    break;

                case ProductSortField.Type:
                    query = sortDescending ? query
                                                  .OrderByDescending(Product => Product.ProductType.Name)
                                                  .ThenBy(Product => Product.Name)
                                                  .ThenBy(p => p.Id)
                                           : query
                                                  .OrderBy(Product => Product.ProductType.Name)
                                                  .ThenBy(Product => Product.Name)
                                                  .ThenBy(p => p.Id);
                    break;

                default:
                    query = query.OrderBy(Product => Product.Name)
                        .ThenBy(Product => Product.Price).ThenBy(p => p.Id);
                    break;
            }
        }
    }
}
