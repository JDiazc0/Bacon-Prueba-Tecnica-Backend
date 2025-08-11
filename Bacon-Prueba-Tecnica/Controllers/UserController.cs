using AspNetCore.Identity.MongoDbCore.Models;
using Bacon_Prueba_Tecnica.DTOs.Requests;
using Bacon_Prueba_Tecnica.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Bacon_Prueba_Tecnica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // Post: api/user/register
        // Resgister a new user
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            // Validate the request
            if (request == null)
            {
                return BadRequest("Invalid request");
            }

            // Register the user
            var response = await _userService.RegisterAsync(request);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        // Post: api/user/login
        // Login a user
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Validate the request
            if (request == null)
            {
                return BadRequest("Invalid request");
            }

            // Login the user
            var response = await _userService.LoginAsync(request);
            if (!response.Success)
            {
                return Unauthorized(response.Message);
            }

            // If login is successful, set the token in cookies
            // Add token to cookies
            Response.Cookies.Append("access_token", response.Data.AccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production", // Only true in production
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(24) // Token valid for 24 hours
            });

            return Ok(response);
        }

        // Post: api/user/logout
        // Logout a user
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            // Clear the access token cookie
            Response.Cookies.Delete("access_token");
            return Ok("Logout success");
        }
    }
}
