namespace Fracto.Api.DTOs
{
    public class AppointmentCreateDto
    {
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; } // only date part will be used
        public string TimeSlot { get; set; } = null!;
    }
}
