using FluentValidation;

namespace ECommerce.UseCases.Types.Commands.UpdateType
{
    public sealed class UpdateTypeCommandValidator:
        AbstractValidator<UpdateTypeCommand>
    {
        public UpdateTypeCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
        }
    }
}
