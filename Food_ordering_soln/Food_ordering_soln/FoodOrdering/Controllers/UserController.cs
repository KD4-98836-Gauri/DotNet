
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using FoodOrdering.Models;

namespace FoodOrdering.Controllers
{
    [Route("user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public UserController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // 1. Signup API
        [HttpPost("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> Signup(SignupDto dto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest(
                    ResultHelper.Failure<string>("Email already exists"));
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Mobile = dto.Mobile
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success("Signup successful."));
        }

        // 2. Signin API
        [HttpPost("signin")]
        [AllowAnonymous]
        public async Task<IActionResult> Signin(SigninDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password ?? ""))
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid email or password"));
            }

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Uid.ToString()
                ),
                new Claim(
                    ClaimTypes.Email,
                    user.Email ?? ""
                )
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials
            );

            var jwtToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(ResultHelper.Success(new
            {
                Token = jwtToken
            }));
        }

        // 3. Get User Profile API
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            var user = await _context.Users.FindAsync(int.Parse(uid));

            if (user == null)
            {
                return NotFound(
                    ResultHelper.Failure<string>("User not found"));
            }

            return Ok(ResultHelper.Success(new
            {
                user.Name,
                user.Email,
                user.Mobile
            }));
        }

        // 4. Update Mobile API
        [HttpPut("mobile")]
        [Authorize]
        public async Task<IActionResult> UpdateMobile(UpdateMobileDto dto)
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            var user = await _context.Users.FindAsync(int.Parse(uid));

            if (user == null)
            {
                return NotFound(
                    ResultHelper.Failure<string>("User not found"));
            }

            user.Mobile = dto.Mobile;

            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success("Mobile updated successfully."));
        }

        // 5. Delete Account API
        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeleteAccount()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            var user = await _context.Users.FindAsync(int.Parse(uid));

            if (user == null)
            {
                return NotFound(
                    ResultHelper.Failure<string>("User not found"));
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success("Account deleted successfully."));
        }
    }
}

