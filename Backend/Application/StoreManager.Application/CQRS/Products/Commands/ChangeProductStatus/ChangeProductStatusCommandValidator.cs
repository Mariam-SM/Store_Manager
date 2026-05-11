using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Products.Commands.ChangeProductStatus
{
    public class ChangeProductStatusCommandValidator : AbstractValidator<ChangeProductStatusCommand>
    {
        public ChangeProductStatusCommandValidator()
        {

            RuleFor(x => x.NewStatus)
                .IsInEnum().WithMessage("NewStatus must be a valid ProductStatus enum value.");
        }
    }
}
