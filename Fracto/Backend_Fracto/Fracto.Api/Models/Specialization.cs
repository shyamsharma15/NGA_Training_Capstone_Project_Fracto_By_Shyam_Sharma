using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Fracto.Models
{
    public class Specialization
    {
        [Key]
        public int SpecializationId { get; set; }

        [Required]
        public string SpecializationName { get; set; } = null!;

        public ICollection<Doctor>? Doctors { get; set; }
    }
}

