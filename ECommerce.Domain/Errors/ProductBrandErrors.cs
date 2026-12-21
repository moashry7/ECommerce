using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Errors;

public static class ProductBrandErrors
{
    public static readonly Error NotFound =
        Error.NotFound("ProductBrand.NotFound", "Product brand was not found.");

    public static readonly Error IdRequired =
        Error.Validation("ProductBrand.IdRequired", "Product brand ID cannot be empty.");

    public static readonly Error NameRequired =
        Error.Validation("ProductBrand.NameRequired", "Product brand name is required.");

    public static readonly Error NameTooLong =
        Error.Validation("ProductBrand.NameTooLong", "Product brand name cannot exceed 100 characters.");

    public static readonly Error AlreadyExists =
        Error.Conflict("ProductBrand.AlreadyExists", "Product brand with the same name already exists.");

    public static readonly Error HasProducts =
        Error.Conflict("ProductBrand.HasProducts", "Product brand has products and cannot be deleted.");
}