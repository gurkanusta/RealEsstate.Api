using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RealEsstate.Api.Data;
using RealEsstate.Api.DTOs;
using RealEsstate.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace RealEsstate.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var email = req.Email.Trim().ToLower();

            var exists = await _db.Users.AnyAsync(x => x.Email.ToLower() == email);
            if (exists) return BadRequest("Bu email zaten kayıtlı.");

            var user = new User
            {
                FullName = req.FullName.Trim(),
                Email = email,
                Role = "User"
            };

            user.PasswordHash = _hasher.HashPassword(user, req.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { user.Id, user.FullName, user.Email, user.Role });
        }

        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var email = req.Email.Trim().ToLower();

            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == email);
            if (user is null) return Unauthorized("Email veya şifre hatalı.");

            var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
            if (verify == PasswordVerificationResult.Failed)
                return Unauthorized("Email veya şifre hatalı.");

            var token = CreateJwt(user);
            return Ok(new { token });
        }

        
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role),
                FullName = User.FindFirstValue("fullName")
            });
        }

        
        [Authorize(Roles = "Admin")]
        [HttpGet("admin-test")]
        public IActionResult AdminTest()
        {
            return Ok("Admin giris basarili");
        }

        
        private string CreateJwt(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("fullName", user.FullName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(6),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("make-admin/{userId:int}")]
        public async Task<IActionResult> MakeAdmin(int userId)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user is null) return NotFound("Kullanici bulunamadi.");

            user.Role = "Admin";
            await _db.SaveChangesAsync();

            return Ok(new { message = "Kullanici Admin yapildi", user.Id, user.Email, user.Role });
        }
    }
}
