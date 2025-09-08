using System;
using System.ComponentModel.DataAnnotations;

namespace Fracto.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public string TimeSlot { get; set; } = null!; // "10:00 AM - 10:30 AM"

        public string Status { get; set; } = "Booked"; // Booked|Cancelled|Confirmed
    }
}
