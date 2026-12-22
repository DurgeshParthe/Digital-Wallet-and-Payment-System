using IdentityService.Application.DTO.Auth;
using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var result = await _authService.RegisterAsync(request);

            if (result.IsDuplicate)
            {
                return Conflict(new
                {
                    Result = result,
                    Message = result.Message

                });
            }

            if (!result.IsSuccess)
            {
                return BadRequest();
            }

            return StatusCode(
                StatusCodes.Status201Created, result);
        }
    }
}
