namespace MedoraClinic.Application.DTOs.Doctor
{
    public class DoctorLocationResponse
    {
        public int LocationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
