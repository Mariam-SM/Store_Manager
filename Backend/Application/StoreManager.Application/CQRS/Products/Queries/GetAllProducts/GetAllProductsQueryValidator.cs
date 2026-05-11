using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Queries.GetAllProducts
{
    public class GetAllProductsQueryValidator :AbstractValidator<GetAllProductsQuery>
    {
        public GetAllProductsQueryValidator()
        {
            RuleFor(x => x.Contract.Id)
                //.Must(id => Guid.TryParse(id.ToString(), out _))
                .Must(id => id == null || id != Guid.Empty)
                .WithMessage("ProductId must be a valid GUID.");

            RuleFor(x => x.Contract.Name)
                .MinimumLength(3).WithMessage("Product name must be at least 3 characters long")
                .MaximumLength(200).WithMessage("Product name must not exceed 200 characters");



            RuleFor(x => x.Contract.Description)
                .MaximumLength(1000)
                .WithMessage("Product Description must not exceed 1000 characters");
          
            RuleFor(x => x.Contract.Price)
                .GreaterThan(0)
                .WithMessage("Price must be greater than 0");
          
            RuleFor(x => x.Contract.Quantity)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Quantity must be greater than or equal to 0");
        }
    }
}
