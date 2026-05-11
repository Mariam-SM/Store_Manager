using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Auth.Commands.Login
{
    public class LoginCommandValidator :AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator() 
        {
            RuleFor(x => x.Contract.Email)
                .NotEmpty()
                .EmailAddress();


            RuleFor(x => x.Contract.Password)
                .NotEmpty()
                .MinimumLength(8);
        }
    }
}
