using System;
using System.ComponentModel.DataAnnotations;

namespace woman_safety_projet.Models
{
    public class Journey
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public virtual User? User { get; set; }

        [Required]
        [StringLength(150)]
        public string FromLocation { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string ToLocation { get; set; } = string.Empty;

        [Required]
        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public double? CurrentLatitude { get; set; }
        public double? CurrentLongitude { get; set; }
        public double? CurrentSpeed { get; set; }

        [StringLength(50)]
        public string? DistanceRemaining { get; set; }

        [StringLength(50)]
        public string? EstimatedArrival { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Active, Completed, Emergency
    }
}
