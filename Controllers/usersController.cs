using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreguntasApi.Data;
using PreguntasApi.DTOs;
using PreguntasApi.Models;

namespace PreguntasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public UsersController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // GET /api/users  (solo admin)
        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            var usersWithUrls = users.Select(u => new {
                u.Id,
                u.Name,
                u.Email,
                u.Role,
                ProfilePictureUrl = string.IsNullOrEmpty(u.ProfilePicture) ? null :
                    $"{Request.Scheme}://{Request.Host}{u.ProfilePicture}"
            });

            return Ok(usersWithUrls);
        }

        // GET /api/users/me
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMe()
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                ProfilePictureUrl = string.IsNullOrEmpty(user.ProfilePicture) ? null :
                    $"{Request.Scheme}://{Request.Host}{user.ProfilePicture}"
            });
        }

        // POST /api/users/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegisterUserDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Email already exists");

            string? imagePath = null;
            if (dto.ProfilePicture != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid() + Path.GetExtension(dto.ProfilePicture.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.ProfilePicture.CopyToAsync(stream);

                imagePath = "/images/" + uniqueFileName;
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "user",
                ProfilePicture = imagePath
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }

        // PATCH /api/users/{id}/role  (solo admin)
        [HttpPatch("{id}/role")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.Role = dto.Role;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                ProfilePictureUrl = string.IsNullOrEmpty(user.ProfilePicture) ? null :
                    $"{Request.Scheme}://{Request.Host}{user.ProfilePicture}"
            });
        }
    }

}
