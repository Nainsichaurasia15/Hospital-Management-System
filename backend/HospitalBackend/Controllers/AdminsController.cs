using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBackend.Data;
using HospitalBackend.DTOs;

namespace HospitalBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminsController : ControllerBase
    {
        private readonly HospitalDbContext _context;

        public AdminsController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginDto loginDto)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == loginDto.Username);

            if (admin == null)
            {
                return Unauthorized(new LoginResponseDto
                {
                    Success = false,
                    Message = "Invalid username or password"
                });
            }

            // In a real application, you should hash the password and compare hashes
            // For this example, we're doing a simple string comparison
            if (admin.Password != loginDto.Password)
            {
                return Unauthorized(new LoginResponseDto
                {
                    Success = false,
                    Message = "Invalid username or password"
                });
            }

            return Ok(new LoginResponseDto
            {
                Success = true,
                Message = "Login successful",
                Username = admin.Username
            });
        }

        [HttpPost("create")]
        public async Task<ActionResult> CreateAdmin(LoginDto adminDto)
        {
            // Check if username already exists
            var existingAdmin = await _context.Admins
                .AnyAsync(a => a.Username == adminDto.Username);

            if (existingAdmin)
            {
                return BadRequest("Username already exists");
            }

            var admin = new Models.Admin
            {
                Username = adminDto.Username,
                Password = adminDto.Password // In production, hash this password
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Login), new { }, new { message = "Admin created successfully" });
        }
    }
}
