using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Products.Commands.CreateProduct
{
    public sealed class CreateProductCommandValidator :
        AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");
            RuleFor(x => x.PictureUrl)
                .NotEmpty().WithMessage("PictureUrl is required.")
                .MaximumLength(500).WithMessage("PictureUrl must not exceed 500 characters.");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.");
            RuleFor(x => x.ProductBrandId)
                .NotEmpty().WithMessage("Brand Id is required.");
            RuleFor(x => x.ProductTypeId)
                .NotEmpty().WithMessage("Type Id is required.");
        }

    }
}
