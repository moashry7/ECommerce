using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Errors;

public static class ProductTypeErrors
{
    public static readonly Error NotFound =
        Error.NotFound("ProductType.NotFound", "Product type was not found.");

    public static readonly Error IdRequired =
        Error.Validation("ProductType.IdRequired", "Product type ID cannot be empty.");

    public static readonly Error NameRequired =
        Error.Validation("ProductType.NameRequired", "Product type name is required.");

    public static readonly Error NameTooLong =
        Error.Validation("ProductType.NameTooLong", "Product type name cannot exceed 100 characters.");

    public static readonly Error AlreadyExists =
        Error.Conflict("ProductType.AlreadyExists", "Product type with the same name already exists.");

    public static readonly Error HasProducts =
        Error.Conflict("ProductType.HasProducts", "Product type has products and cannot be deleted.");
}