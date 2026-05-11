using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Roles;
using StoreManager.Application.Response.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Users.Queries.GetUserById
{
    public record GetUserByIdQuery (string UserId)
        : IRequest<Result<UserResponse>>

    {
    }
}
