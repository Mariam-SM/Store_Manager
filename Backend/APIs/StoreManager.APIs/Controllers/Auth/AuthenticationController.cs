using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManager.Application.Auth.Commands.Login;
using StoreManager.Application.Contracts.Auth;
using StoreManager.Application.CQRS.Auth.Commands.Login;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreManager.APIs.Controllers.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthenticationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        [AllowAnonymous]

        public async Task<IActionResult> Login([FromBody] LoginContract contract)
        {
            var command = new LoginCommand(contract);
            var result = await _mediator.Send(command);
            return StatusCode(result.StatusCode, result);

        }
    }
}
