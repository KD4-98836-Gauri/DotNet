using System.ComponentModel.DataAnnotations;

namespace FoodOrdering.DTOs
{
    public class SignupDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = "";

        [Required, StringLength(72)]
        public string Password { get; set; } = "";

        [Required, RegularExpression(@"[0-9]{10}")]
        public string Mobile { get; set; } = "";
    }
}
