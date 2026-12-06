using Education_Lms.Application.Common;
using Education_Lms.Application.DTOs.Auth;
using Education_Lms.Application.Interfaces.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Education_Lms.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);

                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message, focus = "txtEmailID" });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = CommonMethod.SomethingWentWrong,focus = ""
                });
            }
        }
    }
}