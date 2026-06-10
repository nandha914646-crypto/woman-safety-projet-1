using System;
using System.ComponentModel.DataAnnotations;

namespace woman_safety_projet.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "User"; // User, Police, Admin

        [StringLength(20)]
        public string EmergencyContact { get; set; } = string.Empty;

        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public DateTime? LastUpdated { get; set; }

        [StringLength(50)]
        public string SafetyStatus { get; set; } = "Safe"; // Safe, InJourney, Emergency
    }
}
