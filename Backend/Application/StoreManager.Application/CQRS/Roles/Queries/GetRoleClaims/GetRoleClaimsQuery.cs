using MediatR;
using StoreManager.Application.Common.Results;
using StoreManager.Application.Response.Roles;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.Application.CQRS.Roles.Queries.GetRoleClaims
{
    public record GetRoleClaimsQuery(string RoleId) : IRequest<Result<IEnumerable<RoleClaimResponse>>>
    {

    }
}
