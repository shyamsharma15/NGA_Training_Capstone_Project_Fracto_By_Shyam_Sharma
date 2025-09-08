using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Fracto.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Role is required")]
        [RegularExpression("^(User|Admin)$", ErrorMessage = "Role must be either 'User' or 'Admin'")]
        public string Role { get; set; } = "User"; // User/Admin

        public string? ProfileImagePath { get; set; }


        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<Rating>? Ratings { get; set; }
    }
}
