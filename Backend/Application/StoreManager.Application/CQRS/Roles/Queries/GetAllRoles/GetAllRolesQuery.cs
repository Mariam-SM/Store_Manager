using MediatR;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Contracts.Role;
using StoreManager.Application.Response.Roles;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Roles.Queries.GetAllRoles
{
    public record GetAllRolesQuery (GetAllRolesContract Contract)
        : IRequest<Result<PaginationResult<RoleResponse>>>
    {
    }
}
