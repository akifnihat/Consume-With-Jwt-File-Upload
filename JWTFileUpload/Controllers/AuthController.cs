using JWTFileUpload.DTOs;
using JWTFileUpload.Services;
using Microsoft.AspNetCore.Mvc;

namespace JWTFileUpload.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenService _jwt;
        public AuthController(JwtTokenService jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("login")]
        public ActionResult<ApiResponse<string>> Login([FromBody] LoginDto dto)
        {
            // Simple demo auth; in real app validate from DB
            if (dto.Username == "admin" && dto.Password == "password")
            {
                var token = _jwt.GenerateToken(dto.Username);
                return Ok(ApiResponse<string>.Ok(token, "Logged in"));
            }
            return Unauthorized(ApiResponse<string>.Fail("Invalid credentials"));
        }
    }
}
