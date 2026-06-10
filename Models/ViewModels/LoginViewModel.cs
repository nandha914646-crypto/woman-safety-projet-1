using System.ComponentModel.DataAnnotations;

namespace woman_safety_projet.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role selection is required")]
        [StringLength(20)]
        public string Role { get; set; } = "User"; // User, Police, Admin
    }
}
