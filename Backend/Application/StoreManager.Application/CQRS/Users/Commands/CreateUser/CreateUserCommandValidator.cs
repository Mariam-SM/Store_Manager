using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Users.Commands.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(u => u.Contract.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MinimumLength(3).WithMessage("Full name must be at least 3 characters long.")
                .MaximumLength(100).WithMessage("Full name must not exceed 100 characters.");

            RuleFor(u => u.Contract.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(u => u.Contract.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain at least one number.")
                .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");

            RuleFor(u => u.Contract.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required.")
                .Equal(u => u.Contract.Password).WithMessage("Passwords do not match.");

            RuleFor(u => u.Contract.Roles)
                .NotEmpty().WithMessage("At least one role is required.")
                .Must(roles => roles.All(r => !string.IsNullOrWhiteSpace(r)))
                .WithMessage("Roles cannot contain empty values.");
        }
    }
}