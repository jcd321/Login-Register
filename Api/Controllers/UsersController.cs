using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LoginRegisterSystem.Application.Users.Queries.GetUsersPaged;
using LoginRegisterSystem.Application.Users.Dtos;
using LoginRegisterSystem.Domain.Common;
using System.Threading.Tasks;

namespace LoginRegisterSystem.Api.Controllers
{
    [Authorize]
    public class UsersController : ApiControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResult<UserDto>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetPaged([FromQuery] GetUsersPagedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}
