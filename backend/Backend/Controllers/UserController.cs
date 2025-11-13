using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Services;

namespace Backend.Controllers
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

        // POST: api/User/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            var existingUser = await _userService.GetByUsernameAsync(user.Username);
            if (existingUser != null)
                return BadRequest("Username already exists");

            await _userService.CreateAsync(user);
            return Ok("User registered successfully");
        }

        // POST: api/User/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            var existingUser = await _userService.GetByUsernameAsync(user.Username);
            if (existingUser == null || existingUser.Password != user.Password)
                return BadRequest("Invalid username or password");

            return Ok("Login successful");
        }
    }
}
