using FluentValidation;


namespace ECommerce.UseCases.Types.Commands.CreateType
{
    public sealed class CreateTypeCommandValidator 
        :AbstractValidator<CreateTypeCommand>
    {
        public CreateTypeCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
