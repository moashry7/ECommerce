using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;
namespace ECommerce.Domain.Entities
{
    

    public class ProductBrand : BaseEntity
    {
        public const int MaxNameLength = 100;

        public string Name { get; private set; } = null!;
        public ICollection<Product> Products { get; private set; } = [];

        private ProductBrand() { } // For EF Core

        private ProductBrand(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        public static Result<ProductBrand> Create(Guid id, string name)
        {
            if (id == Guid.Empty)
                return Result<ProductBrand>.Failure(ProductBrandErrors.IdRequired);

            var nameResult = ValidateName(name);
            if (nameResult.IsFailure)
                return Result<ProductBrand>.Failure(nameResult.Error!);

            return Result<ProductBrand>.Success(new ProductBrand(id, name.Trim()));
        }

        public Result UpdateName(string name)
        {
            var nameResult = ValidateName(name);
            if (nameResult.IsFailure)
                return nameResult;

            Name = name.Trim();
            return Result.Success();
        }

        private static Result ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result.Failure(ProductBrandErrors.NameRequired);

            if (name.Trim().Length > MaxNameLength)
                return Result.Failure(ProductBrandErrors.NameTooLong);

            return Result.Success();
        }
    }
}