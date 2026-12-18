using FluentValidation;

namespace ECommerce.UseCases.Brands.Commands.UpdateBrand
{
    public sealed class UpdateBrandCommandValidator :
     AbstractValidator<UpdateBrandCommand>
    {
        public UpdateBrandCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
        }
    
    }
}
