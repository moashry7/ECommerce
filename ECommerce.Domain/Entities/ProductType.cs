using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;
namespace ECommerce.Domain.Entities
{


    public class ProductType : BaseEntity
    {
        public const int MaxNameLength = 100;

        public string Name { get; private set; } = null!;
        public ICollection<Product> Products { get; private set; } = [];

        private ProductType() { } // For EF Core

        private ProductType(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        public static Result<ProductType> Create(Guid id, string name)
        {
            if (id == Guid.Empty)
                return Result<ProductType>.Failure(ProductTypeErrors.IdRequired);

            var nameResult = ValidateName(name);
            if (nameResult.IsFailure)
                return Result<ProductType>.Failure(nameResult.Error!);

            return Result<ProductType>.Success(new ProductType(id, name.Trim()));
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
                return Result.Failure(ProductTypeErrors.NameRequired);

            if (name.Trim().Length > MaxNameLength)
                return Result.Failure(ProductTypeErrors.NameTooLong);

            return Result.Success();
        }
    }
}