using ECommerce.Domain.Entities;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Products.Enums;
using ECommerce.UseCases.Specifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Products.Specifications
{
    public sealed class ProductPagedSpecification : Specification<Product, GetAllProductsResponse>
    {
        public ProductPagedSpecification(string? search = null
            , Guid? brandId = null, Guid? typeId = null
            , ProductSortFiled? sortBy = null, bool sortDescending = false, int? pageNumber = null, int? pageSize = null)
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

            if (sortBy is ProductSortFiled sortField)
                ApplySort(query, sortBy, sortDescending);

            if (pageNumber.HasValue && pageSize.HasValue)
            {
                var skip = (pageNumber - 1) * pageSize.Value;

                query
                    .Skip(skip.Value)
                    .Take(pageSize.Value)
                    .Select(p => new GetAllProductsResponse(

                        p.Id,
                        p.Name,
                        p.Description,
                        p.Price,
                        p.PictureUrl,
                        p.ProductBrand.Name,
                        p.ProductType.Name
                    ));
            }


        }

        private void ApplySort(ISpecificationBuilder<Product, GetAllProductsResponse> query, ProductSortFiled? sortBy, bool sortDescending)
        {
            switch (sortBy)
            {
                case ProductSortFiled.Name:
                    query = sortDescending ? query.OrderByDescending(Product => Product.Name)
                        .ThenBy(Product => Product.Price)
                        : query.OrderBy(Product => Product.Name)
                        .ThenBy(Product => Product.Price);
                    break;

                case ProductSortFiled.Price:
                    query = sortDescending ? query.OrderByDescending(Product => Product.Price)
                        .ThenBy(Product => Product.Name)
                        : query.OrderBy(Product => Product.Price)
                        .ThenBy(Product => Product.Name);
                    break;

                case ProductSortFiled.Brand:
                    query = sortDescending ? query.OrderByDescending(Product => Product.ProductBrand.Name)
                        .ThenBy(Product => Product.Name)
                        : query.OrderBy(Product => Product.ProductBrand.Name)
                        .ThenBy(Product => Product.Name);
                    break;

                case ProductSortFiled.Type:
                    query = sortDescending ? query.OrderByDescending(Product => Product.ProductType.Name)
                        .ThenBy(Product => Product.Name)
                        : query.OrderBy(Product => Product.ProductType.Name)
                        .ThenBy(Product => Product.Name);
                    break;

                default:
                    query = query.OrderBy(Product => Product.Name)
                        .ThenBy(Product => Product.Price);
                    break;
            }
        }
    }
}
