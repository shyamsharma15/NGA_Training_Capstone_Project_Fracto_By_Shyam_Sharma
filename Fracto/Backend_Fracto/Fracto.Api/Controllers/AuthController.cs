using Microsoft.AspNetCore.Mvc;
using Fracto.Data;
using Fracto.Api.DTOs;
using Fracto.Models;
using Fracto.Api.Services;
using BCrypt.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace Fracto.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly JwtTokenService _jwt;
        private readonly IWebHostEnvironment _env;

        public AuthController(ApplicationDbContext db, JwtTokenService jwt, IWebHostEnvironment env)
        {
            _db = db; _jwt = jwt; _env = env;
        }

        // Register accepts multipart/form-data (fields + optional file)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegisterDto dto, IFormFile? file)
        {
            if (_db.Users.Any(x => x.Username == dto.Username))
                return BadRequest(new { message = "Username already exists" });

            string? profilePath = null;

            if (file != null && file.Length > 0)
            {
                // validate file size / extension
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowed.Contains(ext)) return BadRequest(new { message = "Invalid image file type" });
                if (file.Length > 5 * 1024 * 1024) return BadRequest(new { message = "File too large (max 5 MB)" });

                var uploadsFolder = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "images", "profiles");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                profilePath = $"/images/profiles/{fileName}"; // relative URL
            }

            var user = new User
            {
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                ProfileImagePath = profilePath
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            var token = _jwt.CreateToken(user.UserId, user.Username, user.Role);
            return Ok(new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                UserId = user.UserId,
                ProfileImagePath = user.ProfileImagePath
            });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = _db.Users.FirstOrDefault(x => x.Username == dto.Username);
            if (user == null) return Unauthorized(new { message = "Invalid credentials." });

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return Unauthorized(new { message = "Invalid credentials." });

            var token = _jwt.CreateToken(user.UserId, user.Username, user.Role);
            return Ok(new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                UserId = user.UserId,
                ProfileImagePath = user.ProfileImagePath
            });
        }
    }
}

