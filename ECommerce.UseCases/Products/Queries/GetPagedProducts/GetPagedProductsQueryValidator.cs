
using FluentValidation;

namespace ECommerce.UseCases.Products.Queries.GetPagedProducts
{
    public sealed class GetPagedProductsQueryValidator
        : AbstractValidator<GetPagedProductsQuery>
    {
        public GetPagedProductsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithErrorCode("Product.PageNumber.Invalid")
                .WithMessage("Page number must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 1000)
                .WithErrorCode("Product.PageSize.Invalid")
                .WithMessage("Page size must be between 1 and 1000.");
        }
    }
}
