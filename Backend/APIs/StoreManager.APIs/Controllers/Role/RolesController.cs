using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManager.Application.Contracts.Role;
using StoreManager.Application.CQRS.Roles.Queries.GetAllRoles;
using StoreManager.Application.CQRS.Roles.Queries.GetRoleClaims;
using StoreManager.Domain.Constants;

namespace StoreManager.APIs.Controllers.Controllers.Role
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]

        public async Task<IActionResult> GetAll([FromQuery] GetAllRolesContract contract)
        {
            var result = await mediator.Send(new GetAllRolesQuery(contract));
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}/claims")]
        public async Task<IActionResult> GetClaims(string id)
        {
            var result = await mediator.Send(new GetRoleClaimsQuery(id));
            return StatusCode(result.StatusCode, result);
        }
    }
}
