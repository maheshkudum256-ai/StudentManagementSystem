using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Helpers;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtHelper _jwtHelper;

        public AuthController(JwtHelper jwtHelper)
        {
            _jwtHelper = jwtHelper;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginModel login)
        {
            if (login == null)
            {
                return BadRequest("Login data is required.");
            }

            if (string.IsNullOrWhiteSpace(login.Username))
            {
                return BadRequest("Username is required.");
            }

            if (string.IsNullOrWhiteSpace(login.Password))
            {
                return BadRequest("Password is required.");
            }

            if (login.Username == "admin" &&
                login.Password == "admin123")
            {
                var token = _jwtHelper.GenerateToken(login.Username);

                return Ok(new
                {
                    Token = token
                });
            }

            return Unauthorized();
        }
    }
}