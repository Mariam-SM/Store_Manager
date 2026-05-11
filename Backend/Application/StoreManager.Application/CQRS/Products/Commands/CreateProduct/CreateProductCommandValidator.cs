using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Commands.CreateProduct
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MinimumLength(3).WithMessage("Product name must be at least 3 characters long")
                .MaximumLength(200).WithMessage("Product name must not exceed 200 characters.");

            RuleFor(p => p.Description)
                .MaximumLength(1000).WithMessage("Product description must not exceed 1000 characters.");

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Product price must be greater than 0.")
                .NotEmpty().WithMessage("Product price is required.");

            RuleFor(p => p.Quantity)
                .GreaterThan(0).WithMessage("Product quantity must be greater than 0.")
                .NotEmpty().WithMessage("Product quantity is required.");

        }
    }
}
