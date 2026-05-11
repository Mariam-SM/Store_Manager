using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoreManager.Application.Common.Pagination;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Contracts.Role;
using StoreManager.Application.Response.Roles;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Roles.Queries.GetAllRoles
{
    public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, Result<PaginationResult<RoleResponse>>>
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public GetAllRolesQueryHandler(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<Result<PaginationResult<RoleResponse>>> Handle(
            GetAllRolesQuery request, CancellationToken cancellationToken)
        {
            var roles = await _roleManager.Roles.AsNoTracking()
                .Skip((request.Contract.PageIndex - 1) * request.Contract.PageSize)
                .Take(request.Contract.PageSize)
                .Select(r => new RoleResponse { RoleId = r.Id, RoleName = r.Name! })
                .ToListAsync(cancellationToken);

            var totalCount = await _roleManager.Roles.CountAsync(cancellationToken);
            var paginationResult = new PaginationResult<RoleResponse>(roles, totalCount, request.Contract.PageIndex, request.Contract.PageSize);

            return Result<PaginationResult<RoleResponse>>.Success(paginationResult);
        }
    }
}
