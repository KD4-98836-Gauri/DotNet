
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

using FoodOrdering.Models;

namespace FoodOrdering.Controllers
{
    [Route("food")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public FoodController(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // 1. Upload Food API
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateFood(
            [FromForm] FoodCreateDto dto)
        {
            string? imageFilename = null;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                var extension = Path.GetExtension(dto.Image.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    return BadRequest(
                        ResultHelper.Failure<string>(
                            "Only JPG, JPEG, PNG and WEBP images are allowed."));
                }

                string folderPath = Path.Combine(
                    _environment.WebRootPath ?? "wwwroot",
                    "foodImages"
                );

                Directory.CreateDirectory(folderPath);

                imageFilename = Guid.NewGuid().ToString() + extension;

                string filePath = Path.Combine(
                    folderPath,
                    imageFilename
                );

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }
            }

            var food = new Food
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                ImageFilename = imageFilename
            };

            _context.Foods.Add(food);
            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(food));
        }

        // 2. Public Food Menu API
        [HttpGet("menu")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMenu()
        {
            var foods = await _context.Foods.ToListAsync();

            return Ok(ResultHelper.Success(foods));
        }
    }
}

