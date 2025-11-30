using Microsoft.AspNetCore.Mvc;
using Miko.Domain.Core._common.Entities;
using Miko.Domain.Core.UserAgg.Contracts;
using Miko.Domain.Core.UserAgg.Dtos;

namespace Miko.Presentation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserAppService _userAppService;
        public UserController(IUserAppService userAppService)
        {
            _userAppService = userAppService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto model, CancellationToken cancellationToken)
        {
            var registerResult = await _userAppService.Register(model, cancellationToken);
            if (!registerResult.IsSuccess)
                return BadRequest(registerResult);
            return Ok(registerResult);

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto model, CancellationToken cancellationToken)
        {
            var loginResult = await _userAppService.Login(model, cancellationToken);
            if (!loginResult.IsSuccess)
                return Unauthorized(loginResult);

            return Ok(loginResult);

        }



    }
}
