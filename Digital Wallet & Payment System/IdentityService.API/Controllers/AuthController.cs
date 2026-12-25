using IdentityService.Application.DTO.Auth;
using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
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

        [AllowAnonymous]
        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var result = await _authService.LoginAsync(loginRequest);

            if (!result.IsSuccess)
            {
                return Unauthorized(result);    
            }

            return Ok(result);
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirst("sub")?.Value;

            return Ok(new
            {
                UserId = userId,
                Message = "You are authenticated."
            });
        }
    }
}
