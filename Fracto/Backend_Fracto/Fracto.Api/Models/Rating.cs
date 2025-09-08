using System;
using System.ComponentModel.DataAnnotations;

namespace Fracto.Models
{
    public class Rating
    {
        [Key]
        public int RatingId { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; } 

        public int UserId { get; set; }
        public User? User { get; set; }

        [Range(1, 5)]
        public int RatingValue { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
