using Microsoft.AspNetCore.Mvc;
using LoginRegisterSystem.Application.Users.Commands.RegisterUser;
using LoginRegisterSystem.Application.Users.Commands.LoginUser;
using LoginRegisterSystem.Application.Users.Dtos;
using System;
using System.Threading.Tasks;

namespace LoginRegisterSystem.Api.Controllers
{
    public class AuthController : ApiControllerBase
    {
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Guid))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            var userId = await Mediator.Send(command);
            return Ok(userId);
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TokenDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var response = await Mediator.Send(command);
            return Ok(response);
        }
    }
}
