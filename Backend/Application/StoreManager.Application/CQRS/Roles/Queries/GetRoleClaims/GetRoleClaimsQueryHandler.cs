using MediatR;
using Microsoft.AspNetCore.Identity;
using StoreManager.Application.Common.Exceptions;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Roles;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Roles.Queries.GetRoleClaims
{
    public class GetRoleClaimsQueryHandler : IRequestHandler<GetRoleClaimsQuery, Result<IEnumerable<RoleClaimResponse>>>
        {

        private readonly RoleManager<IdentityRole> _roleManager;

        public GetRoleClaimsQueryHandler(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        Task<Result<IEnumerable<RoleClaimResponse>>> IRequestHandler<GetRoleClaimsQuery, Result<IEnumerable<RoleClaimResponse>>>.Handle(GetRoleClaimsQuery request, CancellationToken cancellationToken)
        {
            var role = _roleManager.FindByIdAsync(request.RoleId).Result;
            if (role is null) 
                throw new NotFoundException($"Role with ID {request.RoleId} not found.");

            var claims = _roleManager.GetClaimsAsync(role).Result;

            var response = claims.Select(c => new RoleClaimResponse
            {
                Type = c.Type,
                Value = c.Value
            });

            return Task.FromResult(Result<IEnumerable<RoleClaimResponse>>.Success(response, $"Claims for role with id {request.RoleId} retrieved successfully"));
        }
    }
}
