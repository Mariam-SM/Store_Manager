using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Contracts.User;
using StoreManager.Application.Response.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Users.Commands.CreateUser
{
    public record CreateUserCommand
        ( CreateUserContract Contract)

        : IRequest<Result<UserResponse>>
    {
    }
}
