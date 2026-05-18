using System.ComponentModel.DataAnnotations;

namespace Talabat.APIs.Dtos
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]

        public string DisplayName { get; set; }
        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]).{6,10}$",
        ErrorMessage = "Password must contain at least 1 Uppercase, 1 Lowercase, 1 Digit, and 1 Special Character")]
        public string Password { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

    }
}
