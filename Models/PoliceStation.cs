using System.ComponentModel.DataAnnotations;

namespace woman_safety_projet.Models
{
    public class PoliceStation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Required]
        [StringLength(100)]
        public string District { get; set; } = string.Empty;
    }
}
