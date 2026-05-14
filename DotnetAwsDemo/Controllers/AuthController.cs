using DotnetAwsDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAwsDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(ITokenService tokenService) : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Replace with real user validation
            if (request.Username != "admin" || request.Password != "password")
                return Unauthorized();

            return Ok(new { token = tokenService.GenerateToken(request.Username) });
        }
    }

    public record LoginRequest(string Username, string Password);
}
