using FoodOrdering.DTOs;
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
        private readonly AppDbContext dbContext;
        private readonly IConfiguration configuration;

        public UserController(AppDbContext context, IConfiguration configuration)
        {
            dbContext = context;
            this.configuration = configuration;
        }

        // 1. Signup API
        [HttpPost("signup")]
        [AllowAnonymous]
        public IActionResult Signup([FromBody] SignupDto dto)
        {
            if (Encoding.UTF8.GetByteCount(dto.Password) > 72)
                return BadRequest(ResultHelper.Failure<string>("Password exceeds 72 bytes."));

            var existingUser = dbContext.Users
                .FirstOrDefault(u => u.Email == dto.Email);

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

            dbContext.Users.Add(user);
            dbContext.SaveChanges();

            return Ok(ResultHelper.Success("Signup successful."));
        }

        // 2. Signin API
        [HttpPost("signin")]
        [AllowAnonymous]
        public IActionResult Signin([FromBody] SigninDto dto)
        {
            var user = dbContext.Users
                .FirstOrDefault(u => u.Email == dto.Email);

            if (Encoding.UTF8.GetByteCount(dto.Password) > 72 || user == null ||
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
                    configuration["Jwt:Key"]!
                )
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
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
        public IActionResult GetProfile()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            var user = dbContext.Users.Find(int.Parse(uid));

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
        public IActionResult UpdateMobile([FromBody] UpdateMobileDto dto)
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            var user = dbContext.Users.Find(int.Parse(uid));

            if (user == null)
            {
                return NotFound(
                    ResultHelper.Failure<string>("User not found"));
            }

            user.Mobile = dto.Mobile;

            dbContext.SaveChanges();

            return Ok(ResultHelper.Success("Mobile updated successfully."));
        }

        // 5. Delete Account API
        [HttpDelete]
        [Authorize]
        public IActionResult DeleteAccount()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            var user = dbContext.Users.Find(int.Parse(uid));

            if (user == null)
            {
                return NotFound(
                    ResultHelper.Failure<string>("User not found"));
            }

            // Remove dependent rows first, in the same SaveChanges call.
            var orders = dbContext.Orders.Include(o => o.OrderDetails)
                .Where(o => o.Uid == user.Uid).ToList();

            foreach (var order in orders)
            {
                dbContext.OrderDetails.RemoveRange(order.OrderDetails);
            }
            dbContext.Orders.RemoveRange(orders);
            dbContext.Users.Remove(user);
            dbContext.SaveChanges();

            return Ok(ResultHelper.Success("Account deleted successfully."));
        }
    }
}
