namespace MedoraClinic.Application.DTOs.Doctor
{
    public class DoctorProfileResponse
    {
        public int DoctorProfileId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public int SpecialityId { get; set; }
        public string SpecialityName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Bio { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
    }
}
