
using System.ComponentModel.DataAnnotations;

namespace PreguntasApi.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]

        public string Name { get; set; } = string.Empty;
        [Required]

        public string Email { get; set; } = string.Empty;
        [Required]

        public string PasswordHash { get; set; } = string.Empty;
        [Required]

        public string Role { get; set; } = "user";

        public string? ProfilePicture { get; set; }
    }
}
