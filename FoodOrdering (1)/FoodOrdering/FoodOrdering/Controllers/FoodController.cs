using FoodOrdering.DTOs;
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
        private readonly AppDbContext dbContext;
        private readonly IWebHostEnvironment environment;

        public FoodController(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            dbContext = context;
            this.environment = environment;
        }

        // 1. Upload Food API
        [HttpPost]
        [Authorize]
        public IActionResult CreateFood(
            [FromForm] FoodCreateDto dto)
        {
            if (decimal.Round(dto.Price, 2) != dto.Price)
                return BadRequest(ResultHelper.Failure<string>("Use at most two decimal places."));

            if (dto.Image != null && dto.Image.Length > 5 * 1024 * 1024)
                return BadRequest(ResultHelper.Failure<string>("Maximum image size is 5 MB."));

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
                    environment.WebRootPath ?? "wwwroot",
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
                    dto.Image.CopyTo(stream);
                }
            }

            var food = new Food
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                ImageFilename = imageFilename
            };

            dbContext.Foods.Add(food);
            dbContext.SaveChanges();

            return Ok(ResultHelper.Success(food));
        }

        // 2. Public Food Menu API
        [HttpGet("menu")]
        [AllowAnonymous]
        public IActionResult GetMenu()
        {
            var foods = dbContext.Foods.ToList();

            return Ok(ResultHelper.Success(foods));
        }
    }
}
