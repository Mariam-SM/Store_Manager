using MediatR;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Contracts.User;
using StoreManager.Application.Response.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Users.Queries.GetAllUsers
{
    public record GetAllUsersQuery(GetAllUsersContract Contract) : IRequest<Result<PaginationResult<UserResponse>>>
    {
    }
}
