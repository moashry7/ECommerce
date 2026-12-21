using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Errors;

public static class ProductErrors
{
    public static readonly Error NotFound =
    Error.NotFound("Product.NotFound", "Product was not found.");

    public static readonly Error NameRequired =
        Error.Validation("Product.NameRequired", "Product name is required.");

    public static readonly Error NameTooLong =
        Error.Validation("Product.NameTooLong", "Product name cannot exceed 100 characters.");

    public static readonly Error DescriptionRequired =
        Error.Validation("Product.DescriptionRequired", "Product description is required.");

    public static readonly Error DescriptionTooLong =
        Error.Validation("Product.DescriptionTooLong", "Product description cannot exceed 1000 characters.");

    public static readonly Error PictureUrlRequired =
        Error.Validation("Product.PictureUrlRequired", "Product picture URL is required.");

    public static readonly Error PictureUrlTooLong =
        Error.Validation("Product.PictureUrlTooLong", "Product picture URL cannot exceed 500 characters.");

    public static readonly Error InvalidPrice =
        Error.Validation("Product.InvalidPrice", "Product price must be greater than zero.");

    public static readonly Error ProductBrandRequired =
        Error.Validation("Product.ProductBrandRequired", "Product brand ID cannot be empty.");

    public static readonly Error ProductTypeRequired =
        Error.Validation("Product.ProductTypeRequired", "Product type ID cannot be empty.");

    public static readonly Error AlreadyExists =
        Error.Conflict("Product.AlreadyExists", "Product with the same name already exists.");

    public static readonly Error CreateFailed =
        Error.Failure("Product.CreateFailed", "Product could not be created.");

    public static readonly Error UpdateFailed =
        Error.Failure("Product.UpdateFailed", "Product could not be updated.");

    public static readonly Error DeleteFailed =
        Error.Failure("Product.DeleteFailed", "Product could not be deleted.");

}
