using System.ComponentModel.DataAnnotations;

namespace LibraryReservationSystemAPI.Model
{
    public class LoginDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }

}
