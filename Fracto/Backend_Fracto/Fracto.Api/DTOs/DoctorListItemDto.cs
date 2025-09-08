namespace Fracto.Api.DTOs
{
    public class DoctorListItemDto
    {
        public int DoctorId { get; set; }
        public string Name { get; set; } = null!;
        public string City { get; set; } = null!;
        public int SpecializationId { get; set; }
        public string SpecializationName { get; set; } = null!;
        public double Rating { get; set; }
    }
}
