using Hospital.PL.Models.Requests;
using Hospital.PL.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private static readonly string[] SupportedRoles =
        {
            "Administrator",
            "Manager",
            "Registered"
        };

        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            return Ok(SupportedRoles);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var role = SupportedRoles.FirstOrDefault(r =>
                string.Equals(r, request.Role, StringComparison.OrdinalIgnoreCase));

            if (role is null)
            {
                return BadRequest("Supported roles: Administrator, Manager, Registered.");
            }

            return Ok(new LoginResponse
            {
                Role = role,
                Token = "demo-token:" + role,
                Explanation = "Copy token value, click Authorize in Swagger and enter only: demo-token:" + role
            });
        }
    }
}
