using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.ProductStatusHistories.Queries.GetAllProductStatusHistories
{
    public class GetProductStatusHistoriesQueryValidator : AbstractValidator<GetProductStatusHistoriesQuery>
    {
        public GetProductStatusHistoriesQueryValidator()
        {
            RuleFor(x => x.ProductId)
                .Must(id => id == null || id != Guid.Empty)
                .WithMessage("ProductId must be a valid GUID.");

            RuleFor(x => x.ProductName)
                .MinimumLength(3).WithMessage("Product name must be at least 3 characters long")
                .MaximumLength(200).WithMessage("Product name must not exceed 200 characters");



          
        }

    }
}
