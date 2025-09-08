using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Fracto.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string City { get; set; } = null!;

        public int SpecializationId { get; set; }
        public Specialization? Specialization { get; set; }

        public double Rating { get; set; } = 0.0;

        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<Rating>? Ratings { get; set; }
    }
}

