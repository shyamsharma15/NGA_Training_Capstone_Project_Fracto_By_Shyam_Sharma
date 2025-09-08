namespace Fracto.Api.DTOs
{
    public class AppointmentResponseDto
    {
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
