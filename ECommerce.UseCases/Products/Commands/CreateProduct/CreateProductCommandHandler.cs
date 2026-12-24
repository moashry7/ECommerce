using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Products.Commands.CreateProduct
{
    public sealed class CreateProductCommandHandler(
        IRepository<Product> repository,
        IUnitOfWork unitOfWork,
        IAttachmentService attachments) : IRequestHandler<CreateProductCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken ct)
        {
            var upload = await attachments.UploadAttachmentAsync(command.Image);
            if (upload.IsFailure)
                return Result<Guid>.Failure(upload.Error!);

            var productResult = Product.Create(
             command.Name,
             command.Description,
             upload.Value,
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

