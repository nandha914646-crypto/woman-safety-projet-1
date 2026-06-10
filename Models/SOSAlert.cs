using System;
using System.ComponentModel.DataAnnotations;

namespace woman_safety_projet.Models
{
    public class SOSAlert
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public virtual User? User { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Required]
        public DateTime AlertTime { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Active, Resolved

        [StringLength(100)]
        public string? ResolvedBy { get; set; }

        public DateTime? ResolvedTime { get; set; }
    }
}
