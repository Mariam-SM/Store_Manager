using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Contracts.Auth;
using StoreManager.Application.Response.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Auth.Commands.Login
{
    public record LoginCommand (LoginContract Contract) : IRequest<Result<LoginResponse>>
    {
    }
}
