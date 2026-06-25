namespace FitnessTracker.API.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Weight { get; set; }
        public decimal Height { get; set; }
        public string Goal { get; set; }
    }
}
