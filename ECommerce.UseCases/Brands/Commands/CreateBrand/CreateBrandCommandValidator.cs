using FluentValidation;

namespace ECommerce.UseCases.Brands.Commands.CreateBrand
{
    public sealed class CreateBrandCommandValidator
        :AbstractValidator<CreateBrandCommand>
    {
        public CreateBrandCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
