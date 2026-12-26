using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.DTOs
{
    public class SigninDto
    {
        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = "";

        [Required, StringLength(72)]
        public string Password { get; set; } = "";
    }
}
