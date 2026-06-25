using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.API.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Weight { get; set; }
        public decimal Height { get; set; }
        public string Goal { get; set; }
    }
}
