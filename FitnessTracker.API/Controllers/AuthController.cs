using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using FitnessTracker.API.DTOs.Auth;
using FitnessTracker.API.Services;
using FitnessTracker.Core.Entities;
using FitnessTracker.Infrastructure.Data;

namespace FitnessTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthController(ApplicationDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser != null) return BadRequest("Email already exists");

            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
            var passwordHash = Convert.ToBase64String(hashedBytes);

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = passwordHash,
                FirstName = dto.FirstName ?? "User",
                LastName = dto.LastName,
                Weight = dto.Weight > 0 ? dto.Weight : 75,
                Height = dto.Height > 0 ? dto.Height : 180,
                Goal = dto.Goal ?? "Набор массы"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponseDto { Token = token, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, Weight = user.Weight, Height = user.Height, Goal = user.Goal });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return Unauthorized("Invalid email or password");

            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));
            var computedHash = Convert.ToBase64String(hashedBytes);

            if (computedHash != user.PasswordHash) return Unauthorized("Invalid email or password");

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponseDto { Token = token, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName, Weight = user.Weight, Height = user.Height, Goal = user.Goal });
        }
    }
}
