using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManager.Application.Contracts.User;
using StoreManager.Application.CQRS.Users.Commands.CreateUser;
using StoreManager.Application.CQRS.Users.Queries.GetAllUsers;
using StoreManager.Application.CQRS.Users.Queries.GetUserById;
using StoreManager.Domain.Constants;


namespace StoreManager.APIs.Controllers.Controllers.User
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize(Policy = AppClaims.UsersCreate)]

        public async Task<IActionResult> Create([FromBody] CreateUserContract contract)
        {
            var result = await mediator.Send(new CreateUserCommand(contract));
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Policy = AppClaims.UsersView)]

        public async Task<IActionResult> GetAll([FromQuery] GetAllUsersContract contract)
        {
            var result = await mediator.Send(new GetAllUsersQuery(contract));
            return StatusCode(result.StatusCode, result);
        }


        [HttpGet("{id}")]
        [Authorize(Policy = AppClaims.UsersView)]

        public async Task<IActionResult> GetById(string id)
        {
            var result = await mediator.Send(new GetUserByIdQuery(id));
            return StatusCode(result.StatusCode, result);
        }
    }
}
