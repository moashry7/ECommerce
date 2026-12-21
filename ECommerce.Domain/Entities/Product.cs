using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Entities;

public class Product : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 1000;
    public const int MaxPictureUrlLength = 500;

    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string PictureUrl { get; private set; } = null!;
    public decimal Price { get; private set; }

    public Guid ProductBrandId { get; private set; }
    public ProductBrand ProductBrand { get; private set; } = null!;

    public Guid ProductTypeId { get; private set; }
    public ProductType ProductType { get; private set; } = null!;

    private Product()
    {
        // For EF Core
    }

    private Product(
        string name,
        string description,
        string pictureUrl,
        decimal price,
        Guid productBrandId,
        Guid productTypeId)
    {
        Id = Guid.NewGuid();

        Name = name;
        Description = description;
        PictureUrl = pictureUrl;
        Price = price;
        ProductBrandId = productBrandId;
        ProductTypeId = productTypeId;
    }

    public static Result<Product> Create(
        string name,
        string description,
        string pictureUrl,
        decimal price,
        Guid productBrandId,
        Guid productTypeId)
    {
        var nameResult = ValidateName(name);
        if (nameResult.IsFailure)
            return Result<Product>.Failure(nameResult.Error!);

        var descriptionResult = ValidateDescription(description);
        if (descriptionResult.IsFailure)
            return Result<Product>.Failure(descriptionResult.Error!);

        var pictureUrlResult = ValidatePictureUrl(pictureUrl);
        if (pictureUrlResult.IsFailure)
            return Result<Product>.Failure(pictureUrlResult.Error!);

        var priceResult = ValidatePrice(price);
        if (priceResult.IsFailure)
            return Result<Product>.Failure(priceResult.Error!);

        var brandResult = ValidateProductBrand(productBrandId);
        if (brandResult.IsFailure)
            return Result<Product>.Failure(brandResult.Error!);

        var typeResult = ValidateProductType(productTypeId);
        if (typeResult.IsFailure)
            return Result<Product>.Failure(typeResult.Error!);

        var product = new Product(
            name.Trim(),
            description.Trim(),
            pictureUrl.Trim(),
            price,
            productBrandId,
            productTypeId);

        return Result<Product>.Success(product);
    }

    public Result UpdateDetails(
        string name,
        string description,
        string pictureUrl,
        decimal price)
    {
        var nameResult = ValidateName(name);
        if (nameResult.IsFailure)
            return nameResult;

        var descriptionResult = ValidateDescription(description);
        if (descriptionResult.IsFailure)
            return descriptionResult;

        var pictureUrlResult = ValidatePictureUrl(pictureUrl);
        if (pictureUrlResult.IsFailure)
            return pictureUrlResult;

        var priceResult = ValidatePrice(price);
        if (priceResult.IsFailure)
            return priceResult;

        Name = name.Trim();
        Description = description.Trim();
        PictureUrl = pictureUrl.Trim();
        Price = price;

        return Result.Success();
    }

    public Result ChangeBrand(Guid productBrandId)
    {
        var result = ValidateProductBrand(productBrandId);

        if (result.IsFailure)
            return result;

        ProductBrandId = productBrandId;

        return Result.Success();
    }

    public Result ChangeType(Guid productTypeId)
    {
        var result = ValidateProductType(productTypeId);

        if (result.IsFailure)
            return result;

        ProductTypeId = productTypeId;

        return Result.Success();
    }

    private static Result ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure(ProductErrors.NameRequired);

        if (name.Trim().Length > MaxNameLength)
            return Result.Failure(ProductErrors.NameTooLong);

        return Result.Success();
    }

    private static Result ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return Result.Failure(ProductErrors.DescriptionRequired);

        if (description.Trim().Length > MaxDescriptionLength)
            return Result.Failure(ProductErrors.DescriptionTooLong);

        return Result.Success();
    }

    private static Result ValidatePictureUrl(string pictureUrl)
    {
        if (string.IsNullOrWhiteSpace(pictureUrl))
            return Result.Failure(ProductErrors.PictureUrlRequired);

        if (pictureUrl.Trim().Length > MaxPictureUrlLength)
            return Result.Failure(ProductErrors.PictureUrlTooLong);

        return Result.Success();
    }

    private static Result ValidatePrice(decimal price)
    {
        if (price <= 0)
            return Result.Failure(ProductErrors.InvalidPrice);

        return Result.Success();
    }

    private static Result ValidateProductBrand(Guid productBrandId)
    {
        if (productBrandId == Guid.Empty)
            return Result.Failure(ProductErrors.ProductBrandRequired);

        return Result.Success();
    }

    private static Result ValidateProductType(Guid productTypeId)
    {
        if (productTypeId == Guid.Empty)
            return Result.Failure(ProductErrors.ProductTypeRequired);

        return Result.Success();
    }


}
