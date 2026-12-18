using ECommerce.Domain.Entities;
using ECommerce.UseCases.Brands.Dtos;
using ECommerce.UseCases.Specifications;
using ECommerce.UseCases.Types.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Types.Specifications
{
    public class TypesListSpecification : Specification<ProductType, GetAllTypesResponse>
    {
        public TypesListSpecification()
        {
            Query
                .OrderBy(type => type.Name)
                .Select(type => new GetAllTypesResponse(
                    type.Id,
                    type.Name
                ));
        }
    }

}
