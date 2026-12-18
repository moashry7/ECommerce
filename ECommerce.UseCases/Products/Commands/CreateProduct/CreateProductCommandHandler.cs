using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Products.Commands.CreateProduct
{
    public sealed class CreateProductCommandHandler(
        IRepository<Product> repository,
        IUnitOfWork unitOfWork) : IRequestHandler<CreateProductCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken ct)
        {
            var productResult = Product.Create(
             command.Name,
             command.Description,
             command.PictureUrl,
             command.Price,
             command.ProductBrandId,
             command.ProductTypeId);

            if (productResult.IsFailure)
                return Result<Guid>.Failure(productResult.Error!);

            var product = productResult.Value;

             repository.Add(product);
            await unitOfWork.SaveChangesAsync(ct);

            return Result<Guid>.Success(product.Id);
        }

    }

}

