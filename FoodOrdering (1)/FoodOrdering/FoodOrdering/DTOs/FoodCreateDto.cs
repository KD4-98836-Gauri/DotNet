using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.DTOs
{
    public class FoodCreateDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Range(typeof(decimal), "0.01", "99999999.99")]
        public decimal Price { get; set; }
        [Required, StringLength(500)]
        public string Description { get; set; } = "";

        public IFormFile? Image { get; set; }
    }
}
