using Microsoft.AspNetCore.Mvc;
using ServerApi.DTOs.Auth;
using ServerApi.Services.Interfaces;

namespace ServerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) { _auth = auth; }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ok = await _auth.RegisterAsync(dto.Username, dto.Password);
            if (!ok) return BadRequest("Username already exists.");
            return Ok(new { message = "Registered" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var token = await _auth.LoginAsync(dto.Username, dto.Password);
            if (token == null) return Unauthorized("Invalid credentials");
            return Ok(new { token });
        }
    }
}
