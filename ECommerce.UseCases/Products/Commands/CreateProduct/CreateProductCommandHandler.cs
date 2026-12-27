using ECommerce.Domain.Entities;
using ECommerce.Domain.Errors;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Brands.Specifications;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Products.Specifications;
using ECommerce.UseCases.Types.Specifications;
using MediatR;

namespace ECommerce.UseCases.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(
    IRepository<Product> repository,
    IRepository<ProductBrand> brands,
    IRepository<ProductType> types,
    IUnitOfWork unitOfWork,
    IAttachmentService attachments) : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken ct)
    {
        // Check the references before uploading, so a bad id leaves no orphan image.
        if (!await brands.AnyAsync(new BrandForUpdateSpecification(command.ProductBrandId), ct))
            return Result<Guid>.Failure(ProductBrandErrors.NotFound);

        if (!await types.AnyAsync(new TypeForUpdateSpecification(command.ProductTypeId), ct))
            return Result<Guid>.Failure(ProductTypeErrors.NotFound);

        var upload = await attachments.UploadAttachmentAsync(command.Image);
        if (upload.IsFailure)
            return Result<Guid>.Failure(upload.Error);

        var productResult = Product.Create(
            command.Name,
            command.Description,
            upload.Value,
            command.Price,
            command.ProductBrandId,
            command.ProductTypeId);

        if (productResult.IsFailure)
            return Result<Guid>.Failure(productResult.Error);

        var product = productResult.Value;

        repository.Add(product);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<Guid>.Success(product.Id);
    }
}