namespace Fracto.Api.DTOs
{
    public class AdminAppointmentDto
    {
        public int AppointmentId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
